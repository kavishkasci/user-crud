import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-form.component.html',
  styleUrls: ['./user-form.component.css']
})
export class UserFormComponent implements OnInit, OnChanges {
  @Input() user: User | null = null;
  @Output() save = new EventEmitter<User>();
  @Output() clear = new EventEmitter<void>();

  formTitle: string = 'Add New User';
  currentUser: User = this.getEmptyUser();
  isEditMode: boolean = false;

  ngOnInit(): void {
    this.resetForm();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['user'] && this.user) {
      this.isEditMode = true;
      this.formTitle = 'Edit User';
      // Create a copy to avoid mutating the original
      this.currentUser = { ...this.user };
      // Keep password empty for security in edit mode
      this.currentUser.password = '';
    }
  }

  onSubmit(): void {
    if (this.validateForm()) {
      // Create a copy without createdAt/updatedAt for API
      const userToSave: User = {
        id: this.currentUser.id,
        name: this.currentUser.name.trim(),
        email: this.currentUser.email.trim(),
        password: this.currentUser.password
      };

      this.save.emit(userToSave);
      if (!this.isEditMode) {
        this.resetForm();
      }
    }
  }

  onClear(): void {
    this.resetForm();
    this.clear.emit();
  }

  private resetForm(): void {
    this.currentUser = this.getEmptyUser();
    this.isEditMode = false;
    this.formTitle = 'Add New User';
  }

  private getEmptyUser(): User {
    return {
      id: 0,
      name: '',
      email: '',
      password: ''
    };
  }

  private validateForm(): boolean {
    if (!this.currentUser.name.trim()) {
      alert('Name is required');
      return false;
    }

    if (!this.currentUser.email.trim()) {
      alert('Email is required');
      return false;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.currentUser.email)) {
      alert('Please enter a valid email address');
      return false;
    }

    if (!this.isEditMode && !this.currentUser.password) {
      alert('Password is required for new users');
      return false;
    }

    return true;
  }
}