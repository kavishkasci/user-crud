import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService, LoginCredentials } from '../../services/auth.service';

@Component({
  selector: 'app-user-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-login.component.html',
  styleUrl: './user-login.component.css',
})
export class UserLoginComponent {
  credentials: LoginCredentials = {
    username: '',
    password: ''
  };

  isLoading = false;
  errorMessage = '';

  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  onLogin(): void {
    // Reset error
    this.errorMessage = '';
    
    // Basic validation
    if (!this.credentials.username.trim() || !this.credentials.password.trim()) {
      this.errorMessage = 'Please enter both username and password';
      return;
    }
    
    this.isLoading = true;
    
    // Call authentication service
    this.authService.login(this.credentials).subscribe({
      next: (response) => {
        this.isLoading = false;
        
        if (response.success && response.role && response.userId) {
          // Redirect based on role
          if (response.role === 'Admin') {
            this.router.navigate(['/home']);
          } else if (response.role === 'User') {
            // Navigate to user's profile
            this.router.navigate(['/profile', response.userId]);
          } else {
            // Default redirect for other roles
            this.router.navigate(['/home']);
          }
        } else {
          this.errorMessage = response.message || 'Login failed';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Login failed. Please check your credentials.';
        console.error('Login error:', error);
      }
    });
  }

  goToHome(): void {
    this.router.navigate(['/home']);
  }
}
