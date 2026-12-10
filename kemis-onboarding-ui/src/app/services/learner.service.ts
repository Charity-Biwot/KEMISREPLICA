
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CreateLearnerRequest {
  admissionNumber: string;
  firstName: string;
  middleName: string | null;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  grade: string;

  countyOfBirth: string;
  subCountyOfBirth: string;
  locationOfBirth: string | null;

  knecAssessmentNumber: string | null;
  birthCertificateNumber: string | null;
  citizenshipStatus: string | null;

  isOrphan: boolean | null;

  hasSpecialNeeds: boolean;
  specialNeedsType: string | null;

  fatherFullName: string | null;
  fatherPhoneNumber: string | null;

  motherFullName: string | null;
  motherPhoneNumber: string | null;

  guardianFullName: string | null;
  guardianIdNumber: string | null;
  guardianPhoneNumber: string | null;
}

export interface Learner {
  id: number;
  institutionId: number;

  admissionNumber: string;
  firstName: string;
  middleName: string | null;
  lastName: string;

  dateOfBirth: string;
  gender: string;
  grade: string;

  countyOfBirth: string;
  subCountyOfBirth: string;
  locationOfBirth: string | null;

  knecAssessmentNumber: string | null;
  birthCertificateNumber: string | null;
  citizenshipStatus: string | null;

  isOrphan: boolean | null;

  hasSpecialNeeds: boolean;
  specialNeedsType: string | null;

  fatherFullName: string | null;
  fatherPhoneNumber: string | null;

  motherFullName: string | null;
  motherPhoneNumber: string | null;

  guardianFullName: string | null;
  guardianIdNumber: string | null;
  guardianPhoneNumber: string | null;

  passportPhotoPath: string | null;
  birthCertificateDocumentPath: string | null;
  fatherIdDocumentPath: string | null;
  motherIdDocumentPath: string | null;

  isActive: boolean;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class LearnerService {
  private readonly apiUrl = 'http://localhost:5137/api/learners';

  constructor(private http: HttpClient) {}

  getLearners(): Observable<Learner[]> {
    return this.http.get<Learner[]>(this.apiUrl);
  }

  getLearner(id: number): Observable<Learner> {
    return this.http.get<Learner>(`${this.apiUrl}/${id}`);
  }

  registerLearner(request: CreateLearnerRequest): Observable<Learner> {
    return this.http.post<Learner>(this.apiUrl, request);
  }
}
