import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';

import {
  CdeService,
  CdeAssignRequest,
  CommentRequest,
  DecisionRequest
} from '../services/cde';

import {
  InstitutionDetail,
  UserSummary
} from '../services/scde';

type DetailTab = 'form' | 'reports' | 'actions';
type ReportItem = InstitutionDetail['reports'][number];

@Component({
  selector: 'app-cde-institution-details',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styleUrl: './cde-institution-details.scss',
  templateUrl: './cde-institution-details.html',
})
export class CdeInstitutionDetails implements OnInit {

  institution: InstitutionDetail | null = null;

  assignees: UserSummary[] = [];

  loading = true;
  saving = false;
  error = '';
  success = '';

  selectedRole: 'SCDE' | 'CQASO' = 'SCDE';
  selectedAssigneeId = '';

  commentText = '';
  decisionReason = '';

  activeTab: DetailTab = 'form';
  expandedReportKey: string | null = null;

  // Fields of the Institution Onboarding Form tab.
  // `key` is the property name on the institution object returned by the API.
  readonly sections: { title: string; fields: { key: string; label: string; required?: boolean }[] }[] = [
    {
      title: 'Basic Institution Details',
      fields: [
        { key: 'institutionType', label: 'Institution Type', required: true },
        { key: 'name', label: 'Institution Name', required: true },
        { key: 'headOfInstitution', label: 'Head of Institution', required: true },
        { key: 'email', label: 'Email', required: true },
        { key: 'mobileNumber', label: 'Mobile Number', required: true },
        { key: 'onboardingDate', label: 'Onboarding Date' },
        { key: 'applicationType', label: 'Application Type' },
        { key: 'educationalPathway', label: 'Educational Pathway' },
        { key: 'institutionLevel', label: 'Institution Level', required: true },
        { key: 'hasCertificate', label: 'Have a Valid Registration Certificate ?' },
        { key: 'totalLearners', label: 'Total Number of Learners' },
        { key: 'coordinates', label: 'Coordinates' },
        { key: 'cluster', label: 'Cluster' }
      ]
    },
    {
      title: 'Location Information',
      fields: [
        { key: 'county', label: 'County', required: true },
        { key: 'subCounty', label: 'Sub County', required: true },
        { key: 'postalCode', label: 'Postal Code', required: true }
      ]
    },
    {
      title: 'Additional Information',
      fields: [
        { key: 'schoolCategory', label: 'School Category' },
        { key: 'postalLocation', label: 'Postal Location' }
      ]
    }
  ];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private cdeService: CdeService,
    private cdr: ChangeDetectorRef
  ) {}

  async ngOnInit(): Promise<void> {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.error = 'Invalid institution ID.';
      this.loading = false;
      this.cdr.markForCheck();
      return;
    }

    await this.loadInstitution(id);
    await this.loadAssignees();
  }

  // Load institution details
  async loadInstitution(id: number): Promise<void> {
    this.loading = true;
    this.error = '';
    this.cdr.markForCheck();

    try {
      this.institution = await firstValueFrom(
        this.cdeService.getDetails(id)
      );

    } catch (e: any) {
      console.error('Error loading institution details:', e);

      this.error = e?.status === 401
        ? 'Your session has expired. Please sign in again.'
        : e?.status === 403
          ? 'You do not have permission to view this institution.'
          : 'Unable to load institution details. Please try again.';

    } finally {
      this.loading = false;
      this.cdr.markForCheck();
    }
  }

  // Load available officers
  async loadAssignees(): Promise<void> {
    try {
      this.assignees = await firstValueFrom(
        this.cdeService.getAssignees(this.selectedRole)
      );

    } catch (error) {
      console.error('Error loading officers:', error);
      this.assignees = [];

    } finally {
      this.cdr.markForCheck();
    }
  }

  // Change officer role
  async changeRole(): Promise<void> {
    this.selectedAssigneeId = '';
    await this.loadAssignees();
    this.cdr.markForCheck();
  }

  // Assign an officer
  async assignOfficer(): Promise<void> {
    if (!this.institution || !this.selectedAssigneeId) {
      this.error = 'Please select an officer first.';
      this.cdr.markForCheck();
      return;
    }

    const request: CdeAssignRequest = {
      assigneeUserId: this.selectedAssigneeId,
      role: this.selectedRole
    };

    this.saving = true;
    this.error = '';
    this.success = '';
    this.cdr.markForCheck();

    try {
      this.institution = await firstValueFrom(
        this.cdeService.assign(this.institution.id, request)
      );

      this.success = `${this.selectedRole} assigned successfully.`;
      this.selectedAssigneeId = '';

      await this.loadAssignees();

    } catch (e: any) {
      this.error = e?.error?.message || 'Unable to assign the officer.';

    } finally {
      this.saving = false;
      this.cdr.markForCheck();
    }
  }

  // Add review comment
  async addComment(): Promise<void> {
    if (!this.institution || !this.commentText.trim()) {
      this.error = 'Please enter a comment.';
      this.cdr.markForCheck();
      return;
    }

    const request: CommentRequest = {
      text: this.commentText.trim(),
      reportId: null
    };

    this.saving = true;
    this.error = '';
    this.success = '';
    this.cdr.markForCheck();

    try {
      this.institution = await firstValueFrom(
        this.cdeService.addComment(this.institution.id, request)
      );

      this.commentText = '';
      this.success = 'Comment added successfully.';

    } catch (e: any) {
      this.error = e?.error?.message || 'Unable to add the comment.';

    } finally {
      this.saving = false;
      this.cdr.markForCheck();
    }
  }

  // Approve or reject institution
  async makeDecision(approve: boolean): Promise<void> {
    if (!this.institution) {
      return;
    }

    if (!this.institution.canDecide) {
      this.error = 'This institution is not ready for a CDE decision.';
      this.cdr.markForCheck();
      return;
    }

    // A rejection must have a reason.
    // An approval reason is optional.
    if (!approve && !this.decisionReason.trim()) {
      this.error = 'Please provide a reason for rejecting this institution.';
      this.cdr.markForCheck();
      return;
    }

    const action = approve ? 'approve' : 'reject';

    const confirmed = window.confirm(
      `Are you sure you want to ${action} this institution?`
    );

    if (!confirmed) {
      return;
    }

    const request: DecisionRequest = {
      approve,
      reason: this.decisionReason.trim() || null
    };

    this.saving = true;
    this.error = '';
    this.success = '';
    this.cdr.markForCheck();

    try {
      this.institution = await firstValueFrom(
        this.cdeService.decide(this.institution.id, request)
      );

      this.decisionReason = '';

      this.success = approve
        ? 'Institution approved successfully.'
        : 'Institution rejected successfully.';

    } catch (e: any) {
      console.error('Error submitting CDE decision:', e);

      this.error =
        e?.error?.message || 'Unable to submit the decision.';

    } finally {
      this.saving = false;
      this.cdr.markForCheck();
    }
  }

  // ---------- Tabs and display helpers ----------

  selectTab(tab: DetailTab): void {
    this.activeTab = tab;
  }

  get statusClass(): string {
    return 'st-' + (this.institution?.status ?? '').toLowerCase();
  }

  /** Text for a read-only box on the onboarding form. */
  display(key: string): string {
    const row = this.institution as unknown as Record<string, unknown> | null;
    const value = row?.[key];

    if (value === null || value === undefined || value === '') {
      return '';
    }

    if (typeof value === 'boolean') {
      return value ? 'YES' : 'NO';
    }

    if (key === 'onboardingDate') {
      const d = new Date(String(value));
      if (!isNaN(d.getTime())) {
        const dd = String(d.getDate()).padStart(2, '0');
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        return `${dd}-${mm}-${d.getFullYear()}`;
      }
    }

    return String(value);
  }

  /** Reports submitted by one role: SCDE, SCQASO or CQASO. */
  reportsFor(role: 'SCDE' | 'SCQASO' | 'CQASO'): ReportItem[] {
    const reports = this.institution?.reports ?? [];

    return reports.filter(r => {
      const t = (r.type ?? '').toUpperCase().replace(/[^A-Z]/g, '');

      if (role === 'SCDE') return t.startsWith('SCDE');
      if (role === 'SCQASO') return t.startsWith('SCQASO') || t.startsWith('QASO');
      return t.startsWith('CQASO');
    });
  }

  reportKey(r: ReportItem): string {
    return `${r.type}|${r.submittedAt}`;
  }

  toggleReport(r: ReportItem): void {
    const key = this.reportKey(r);
    this.expandedReportKey = this.expandedReportKey === key ? null : key;
  }

  downloadReport(r: ReportItem): void {
    const text = [
      `${r.type} Inspection Report`,
      `Institution: ${this.institution?.name ?? ''}`,
      `Submitted by: ${r.authorName}`,
      `Summary: ${r.summary}`,
      `Recommendation: ${r.recommendation}`
    ].join('\n');

    const url = URL.createObjectURL(new Blob([text], { type: 'text/plain' }));
    const a = document.createElement('a');
    a.href = url;
    a.download = `${r.type}_Inspection_Report.txt`;
    a.click();
    URL.revokeObjectURL(url);
  }

  // Return to CDE dashboard
  goBack(): void {
    this.router.navigate(['/cde-dashboard']);
  }
}