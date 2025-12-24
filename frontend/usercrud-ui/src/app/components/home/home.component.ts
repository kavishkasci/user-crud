import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserFormComponent } from '../user-form/user-form.component';
import { UserTableComponent } from '../user-table/user-table.component';
import { UserService } from '../../services/user.service';
import { User, ApiResponse } from '../../models/user.model';
import { Router } from '@angular/router';
import { UserStateService } from '../../services/user-state.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, UserFormComponent, UserTableComponent ], //RouterModule
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  users: User[] = [];
  selectedUser: User | null = null;
  isLoading: boolean = false;

  constructor(
    private userService: UserService,
    private userStateService: UserStateService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.userStateService.clearCurrentUser(); //clear state
    this.loadUsers();
  }

  loadUsers(): void {
    console.log('loadUsers() called - Starting API call');
    this.isLoading = true;

    this.userService.getAllUsers().subscribe({
      next: (data) => {
        console.log('API Response received:', data);
        this.users = data;
        this.isLoading = false;
        console.log('Users loaded, count:', data.length);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading users:', error);
        alert('Failed to load users. Please check if backend is running.');
        this.isLoading = false;
        console.log('Error occurred, loading stopped');
        this.cdr.detectChanges();
      },
      complete: () => {
        console.log('API request completed (success or error)');
      }
    });
  }

  onSaveUser(user: User): void {
    if (user.id === 0) {
      // Create new user
      this.userService.createUser(user).subscribe({
        next: (response: ApiResponse) => {
          alert(`User created successfully with ID: ${response.id}`);
          this.loadUsers(); // Refresh list
          this.selectedUser = null; // Clear selection
        },
        error: (error) => {
          console.error('Error creating user:', error);
          alert('Failed to create user. Please try again.');
        }
      });
    } else {
      // Update existing user
      this.userService.updateUser(user.id, user).subscribe({
        next: (response: ApiResponse) => {
          alert(`User updated successfully!`);
          this.loadUsers(); // Refresh list
          this.selectedUser = null; // Clear selection
        },
        error: (error) => {
          console.error('Error updating user:', error);
          alert('Failed to update user. Please try again.');
        }
      });
    }
  }

  onEditUser(user: User): void {
    this.selectedUser = { ...user };
  }

  onViewUser(id: number): void {
    // Navigate to user detail page
    this.userStateService.clearCurrentUser();// clear previous state before navigate
    this.router.navigate(['/user', id]);
  }

  onDeleteUser(id: number): void {
    this.userService.deleteUser(id).subscribe({
      next: (response: ApiResponse) => {
        alert(`User deleted successfully!`);
        this.loadUsers(); // Refresh list
        if (this.selectedUser?.id === id) {
          this.selectedUser = null; // Clear selection if deleted user was selected
        }
      },
      error: (error) => {
        console.error('Error deleting user:', error);
        alert('Failed to delete user. Please try again.');
      }
    });
  }

  onClearForm(): void {
    this.selectedUser = null;
  }
}