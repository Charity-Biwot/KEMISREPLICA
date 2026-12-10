
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-hoi-shell',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './hoi-shell.html',
  styleUrl: './hoi-shell.scss'
})
export class HoiShell implements OnInit {

  userName = 'Head of Institution';
  role = 'HOI';
  county = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    if (typeof window === 'undefined') {
      return;
    }

    this.loadUserDetails();
  }

  private loadUserDetails(): void {
    try {
      const user = JSON.parse(
        localStorage.getItem('kemis_user') ?? 'null'
      );

      if (user) {
        this.userName = user.fullName || 'Head of Institution';
        this.role = user.role || 'HOI';
        this.county = user.county || '';
      }
    } catch {
      // Keep default user details if stored data is invalid.
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
