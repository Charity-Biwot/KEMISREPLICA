import {
  ChangeDetectorRef,
  Component,
  Inject,
  OnDestroy,
  OnInit,
  PLATFORM_ID
} from '@angular/core';

import {
  CommonModule,
  isPlatformBrowser
} from '@angular/common';

import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs/operators';

import {
  LearnerService,
  Learner
} from '../../../services/learner.service';

@Component({
  selector: 'app-registered-learners',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './registered-learners.html',
  styleUrl: './registered-learners.scss'
})
export class RegisteredLearners implements OnInit, OnDestroy {

  learners: Learner[] = [];
  searchTerm = '';

  loading = false;
  errorMessage = '';

  private destroyed = false;

  constructor(
    private learnerService: LearnerService,
    private cdr: ChangeDetectorRef,
    @Inject(PLATFORM_ID) private platformId: Object
  ) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadLearners();
    }
  }

  ngOnDestroy(): void {
    this.destroyed = true;
  }

  /** Redraw the screen after async data arrives (needed without zone.js). */
  private refresh(): void {
    if (!this.destroyed) {
      this.cdr.detectChanges();
    }
  }

  loadLearners(): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    if (this.loading) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.refresh();

    this.learnerService.getLearners()
      .pipe(
        finalize(() => {
          this.loading = false;
          this.refresh();
        })
      )
      .subscribe({
        next: (data: Learner[]) => {
          if (!Array.isArray(data)) {
            this.learners = [];
            this.errorMessage =
              'The server returned an unexpected response. Please try again.';
            this.refresh();
            return;
          }

          // Assign a new array so the displayed list updates.
          this.learners = [...data];
          this.refresh();
        },

        error: (error: any) => {
          console.error('LEARNER API ERROR:', error);

          this.learners = [];

          if (error.status === 401) {
            this.errorMessage =
              'Your session has expired or you are not authorized. Please log in again.';
          } else if (error.status === 403) {
            this.errorMessage =
              'Your account does not have permission to view registered learners.';
          } else if (error.status === 404) {
            this.errorMessage =
              'The learner API endpoint was not found. Please check the backend route.';
          } else if (error.status === 0) {
            this.errorMessage =
              'Unable to connect to the server. Please check your connection.';
          } else {
            this.errorMessage =
              error.error?.message ||
              'Unable to load registered learners. Please try again.';
          }

          this.refresh();
        }
      });
  }

  get filteredLearners(): Learner[] {
    const search = this.searchTerm.trim().toLowerCase();

    if (!search) {
      return this.learners;
    }

    return this.learners.filter(learner => {
      const fullName = [
        learner.firstName,
        learner.middleName,
        learner.lastName
      ]
        .filter(Boolean)
        .join(' ')
        .toLowerCase();

      const admissionNumber =
        (learner.admissionNumber || '').toLowerCase();

      const grade =
        (learner.grade || '').toLowerCase();

      return (
        fullName.includes(search) ||
        admissionNumber.includes(search) ||
        grade.includes(search)
      );
    });
  }

  get totalLearners(): number {
    return this.learners.length;
  }
}