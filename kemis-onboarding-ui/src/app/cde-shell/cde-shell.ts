
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import { firstValueFrom } from 'rxjs';
import { filter } from 'rxjs/operators';

import { AuthService } from '../services/auth.service';
import { CdeService } from '../services/cde';

@Component({
  selector: 'app-cde-shell',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './cde-shell.html',
  styleUrl: './cde-shell.scss'
})
export class CdeShell implements OnInit {

  userName = 'CDE';
  role = 'CDE';
  dashboardRoute = '/cde-dashboard';
  county = '';
  unread = 0;

  sidebarCollapsed = false;

  toggleSidebar(): void {
    this.sidebarCollapsed = !this.sidebarCollapsed;
  }

  educationLevels: string[] = [];

  private readonly fallbackLevels: string[] = [
    'Junior School',
    'Primary School',
    'Senior School'
  ];

  selectedLevel = 'Junior School';

  constructor(
    private authService: AuthService,
    private cdeService: CdeService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    if (typeof window === 'undefined') {
      return;
    }

    this.loadUserDetails();
    this.loadEducationLevels();
    this.refreshUnread();

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.refreshUnread();
      });
  }

  private loadUserDetails(): void {
    try {
      const user = JSON.parse(
        localStorage.getItem('kemis_user') ?? 'null'
      );

      if (user) {
        this.userName = user.fullName || 'CDE';
        this.role = user.role || 'CDE';

        const normalizedRole = this.role.trim().toUpperCase();

        if (normalizedRole === 'SCDE') {
          this.dashboardRoute = '/scde-dashboard';
        } else if (normalizedRole === 'QASO') {
          this.dashboardRoute = '/qaso-dashboard';
        } else if (normalizedRole === 'HOI') {
          this.dashboardRoute = '/hoi/learner-registration';
        } else {
          this.dashboardRoute = '/cde-dashboard';
        }

        this.county = user.county || '';
      }
    } catch {
      // Keep default user details if stored data cannot be read.
    }
  }

  private async loadEducationLevels(): Promise<void> {
    try {
      const levels = await firstValueFrom(
        this.cdeService.getEducationLevels()
      );

      this.educationLevels = levels.length
        ? levels
        : this.fallbackLevels;
    } catch {
      this.educationLevels = this.fallbackLevels;
    }

    if (!this.educationLevels.includes(this.selectedLevel)) {
      this.selectedLevel = this.educationLevels[0];
    }

    this.cdr.detectChanges();
  }

  onLevelChange(event: Event): void {
    const select = event.target as HTMLSelectElement;

    this.selectedLevel = select.value;

    this.cdr.detectChanges();
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  private async refreshUnread(): Promise<void> {
    try {
      const notifications = await firstValueFrom(
        this.cdeService.getNotifications()
      );

      this.unread = notifications.filter(
        notification => !notification.isRead
      ).length;

    } catch {
      this.unread = 0;
    }

    this.cdr.detectChanges();
  }
}
