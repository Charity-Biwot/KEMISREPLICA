
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { timeout, finalize } from 'rxjs';

import {
  LearnerService,
  CreateLearnerRequest
} from '../../../services/learner.service';

@Component({
  selector: 'app-learner-registration',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './learner-registration.html',
  styleUrl: './learner-registration.scss'
})
export class LearnerRegistration {

  learner: CreateLearnerRequest = this.createEmptyLearner();

  currentStep = 1;
  readonly totalSteps = 4;

  loading = false;
  successMessage = '';
  errorMessage = '';

  ageValidationMessage = '';
  isAgeValid = true;

  today: string;

  constructor(
    private learnerService: LearnerService,
    private router: Router
  ) {
    this.today = this.getLocalDateString(new Date());
  }

  private createEmptyLearner(): CreateLearnerRequest {
    return {
      admissionNumber: '',
      firstName: '',
      middleName: null,
      lastName: '',
      dateOfBirth: '',
      gender: '',
      grade: '',

      countyOfBirth: '',
      subCountyOfBirth: '',
      locationOfBirth: null,

      knecAssessmentNumber: null,
      birthCertificateNumber: '',
      citizenshipStatus: 'Kenyan',

      isOrphan: false,

      hasSpecialNeeds: false,
      specialNeedsType: null,

      fatherFullName: null,
      fatherPhoneNumber: null,

      motherFullName: null,
      motherPhoneNumber: null,

      guardianFullName: null,
      guardianIdNumber: null,
      guardianPhoneNumber: null
    };
  }

  private getLocalDateString(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  private calculateAge(dateOfBirth: string): number {
    const [year, month, day] = dateOfBirth.split('-').map(Number);

    const birthDate = new Date(year, month - 1, day);
    const today = new Date();

    let age = today.getFullYear() - birthDate.getFullYear();

    const birthdayNotReached =
      today.getMonth() < birthDate.getMonth() ||
      (
        today.getMonth() === birthDate.getMonth() &&
        today.getDate() < birthDate.getDate()
      );

    if (birthdayNotReached) {
      age--;
    }

    return age;
  }

  validateLearnerAge(): void {
    this.ageValidationMessage = '';
    this.isAgeValid = true;

    const dateOfBirth = this.learner.dateOfBirth;
    const grade = this.learner.grade;

    if (!dateOfBirth || !grade) {
      return;
    }

    if (dateOfBirth > this.today) {
      this.isAgeValid = false;
      this.ageValidationMessage =
        'Date of birth cannot be in the future.';
      return;
    }

    const age = this.calculateAge(dateOfBirth);

    if (age < 5) {
      this.isAgeValid = false;
      this.ageValidationMessage =
        'A learner must be at least 5 years old to register.';
      return;
    }

    const gradeNumber = Number(grade.replace('Grade ', ''));

    if (
      !Number.isInteger(gradeNumber) ||
      gradeNumber < 1 ||
      gradeNumber > 12
    ) {
      this.isAgeValid = false;
      this.ageValidationMessage = 'Please select a valid grade.';
      return;
    }

    const expectedAge = gradeNumber + 5;
    const minimumAge = Math.max(5, expectedAge - 2);
    const maximumAge = expectedAge + 2;

    if (age < minimumAge || age > maximumAge) {
      this.isAgeValid = false;
      this.ageValidationMessage =
        `The learner's age for ${grade} should be between ` +
        `${minimumAge} and ${maximumAge} years. ` +
        `The calculated age is ${age}.`;
    }
  }

  nextStep(form: NgForm): void {
    if (this.loading || this.currentStep >= this.totalSteps) {
      return;
    }

    this.errorMessage = '';

    if (form.invalid) {
      form.control.markAllAsTouched();
      this.errorMessage =
        'Please complete all required fields before continuing.';
      return;
    }

    if (this.currentStep === 1) {
      this.validateLearnerAge();

      if (!this.isAgeValid) {
        return;
      }
    }

    if (
      this.currentStep === 3 &&
      this.learner.hasSpecialNeeds &&
      !this.learner.specialNeedsType
    ) {
      this.errorMessage =
        'Please select the learner special needs type.';
      return;
    }

    this.currentStep++;
  }

  previousStep(): void {
    if (this.currentStep > 1 && !this.loading) {
      this.currentStep--;
      this.errorMessage = '';
    }
  }

  goToStep(step: number): void {
    if (
      step >= 1 &&
      step <= this.currentStep &&
      !this.loading
    ) {
      this.currentStep = step;
      this.errorMessage = '';
    }
  }

  registerLearner(form: NgForm): void {
    if (this.currentStep !== this.totalSteps || this.loading) {
      return;
    }

    if (form.invalid) {
      form.control.markAllAsTouched();
      this.errorMessage =
        'Please complete the required fields before submitting.';
      return;
    }

    this.validateLearnerAge();

    if (!this.isAgeValid) {
      this.currentStep = 1;
      return;
    }

    if (
      this.learner.hasSpecialNeeds &&
      !this.learner.specialNeedsType
    ) {
      this.currentStep = 3;
      this.errorMessage =
        'Please select the learner special needs type.';
      return;
    }

    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    const request: CreateLearnerRequest = {
      ...this.learner,

      admissionNumber: this.learner.admissionNumber.trim(),
      firstName: this.learner.firstName.trim(),
      middleName: this.learner.middleName?.trim() || null,
      lastName: this.learner.lastName.trim(),
      gender: this.learner.gender.trim(),
      grade: this.learner.grade.trim(),

      countyOfBirth: this.learner.countyOfBirth.trim(),
      subCountyOfBirth: this.learner.subCountyOfBirth.trim(),
      locationOfBirth: this.learner.locationOfBirth?.trim() || null,

      birthCertificateNumber:
        this.learner.birthCertificateNumber?.trim() || '',

      knecAssessmentNumber:
        this.learner.knecAssessmentNumber?.trim() || null,

      specialNeedsType: this.learner.hasSpecialNeeds
        ? this.learner.specialNeedsType
        : null,

      fatherFullName: this.learner.isOrphan
        ? null
        : this.learner.fatherFullName?.trim() || null,

      fatherPhoneNumber: this.learner.isOrphan
        ? null
        : this.learner.fatherPhoneNumber?.trim() || null,

      motherFullName: this.learner.isOrphan
        ? null
        : this.learner.motherFullName?.trim() || null,

      motherPhoneNumber: this.learner.isOrphan
        ? null
        : this.learner.motherPhoneNumber?.trim() || null,

      guardianFullName: this.learner.isOrphan
        ? this.learner.guardianFullName?.trim() || null
        : null,

      guardianIdNumber: this.learner.isOrphan
        ? this.learner.guardianIdNumber?.trim() || null
        : null,

      guardianPhoneNumber: this.learner.isOrphan
        ? this.learner.guardianPhoneNumber?.trim() || null
        : null
    };

    this.learnerService.registerLearner(request).pipe(
      timeout(30000),
      finalize(() => {
        this.loading = false;
      })
    ).subscribe({
      next: () => {
        this.successMessage = 'Learner registered successfully.';

        this.learner = this.createEmptyLearner();

        this.currentStep = 1;
        this.ageValidationMessage = '';
        this.isAgeValid = true;

        form.resetForm(this.learner);

        this.router.navigate(['/hoi/registered-learners']);
      },

      error: (error: any) => {
        console.error('Learner registration failed:', error);

        this.errorMessage =
          error.name === 'TimeoutError'
            ? 'Registration request timed out. Please check your connection and try again.'
            : error.error?.message ||
              'Unable to register learner. Please try again.';
      }
    });
  }
}
