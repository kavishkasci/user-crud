import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { UserService } from '../../services/user.service';
import { User, UserWithDetails, ApiResponse, City } from '../../models/user.model';
import { Subscription } from 'rxjs';
// import { NavbarComponent } from '../navbar/navbar.component';                                                        
import { UserStateService } from '../../services/user-state.service';

@Component({
  selector: 'app-user-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule ],
  templateUrl: './detail-form.component.html',
  styleUrls: ['./detail-form.component.css']
})
export class UserDetailComponent implements OnInit, OnDestroy {
  user: User = this.getEmptyUser();
  isLoading: boolean = false;
  isSaving: boolean = false;
  userId: number = 0;
  userName: string = '';
  userEmail: string = '';
  cities: City[] = [];                  
  isCitiesLoading: boolean = false;
  isReadOnlyMode: boolean = false;

  locationDetails: any = {
    phone: '',
    address: '',
    city: '',
    state: '',
    country: '',
    postalCode: '',
    dateOfBirth: undefined,
    role: 'User'
  };

  private routeSub!: Subscription;
  errorMessage: string = '';
  hasExistingDetails: boolean = false;

  constructor(
    private route: ActivatedRoute,
    public router: Router, //make public for template
    private userService: UserService,
    private cdr: ChangeDetectorRef,
    private userStateService: UserStateService
  ) { }

  ngOnInit(): void {
  this.routeSub = this.route.params.subscribe(params => {
    const newUserId = +params['id'];
    
    if (newUserId) {
      this.userId = newUserId;
      
      const minimalUser: User = {
        id: this.userId,
        name: '',
        email: ''
      };
      this.userStateService.setCurrentUser(minimalUser);
      
      this.loadCities();
      this.loadUser();
    }
  });
}

  loadCities(): void {
    this.isCitiesLoading = true;
    this.cdr.detectChanges(); //to update the view immediately

    this.userService.getCities().subscribe({
      next: (cities: City[]) => {
        this.cities = cities;
        this.isCitiesLoading = false;
        this.cdr.detectChanges();
        console.log('Cities loaded successfully:', cities);
      },
      error: (error) => {
        console.error('Error loading cities:', error);
        // Fallback cities if API fails
        this.cities = [
          { id: 1, name: 'Colombo' },
          { id: 2, name: 'Kandy' },
          { id: 3, name: 'Galle' },
          { id: 4, name: 'Matara' },
          { id: 5, name: 'Jaffna' }
        ];
        this.isCitiesLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  ngOnDestroy(): void {
    if (this.routeSub) {
      this.routeSub.unsubscribe();
    }
  }

  loadUser(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      this.errorMessage = 'User ID not provided';
      this.isLoading = false;
      this.cdr.detectChanges(); // Trigger change detection
      return;
    }

    const userId = parseInt(id, 10);

    if (isNaN(userId)) {
      this.errorMessage = 'Invalid user ID';
      this.isLoading = false;
      this.cdr.detectChanges(); // Trigger change detection
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.detectChanges(); // Trigger change detection

    // Use the new API endpoint
    this.userService.getUserWithDetails(userId).subscribe({
      next: (userWithDetails: UserWithDetails) => {
        console.log('User with details loaded:', userWithDetails);

        // Map to your component's user object
        this.user = {
          id: userWithDetails.userId,
          name: userWithDetails.name,
          email: userWithDetails.email,
          phone: userWithDetails.phone || '',
          address: userWithDetails.address || '',
          cityId: userWithDetails.cityId, //store city id
          cityName: userWithDetails.cityName || this.getCityNameById(userWithDetails.cityId), //store name for display
          state: userWithDetails.state || '',
          country: userWithDetails.country || '',
          postalCode: userWithDetails.postalCode || '',
          dateOfBirth: userWithDetails.dateOfBirth,
          role: userWithDetails.role || 'User',
          createdAt: userWithDetails.userCreatedAt,
          updatedAt: userWithDetails.userUpdatedAt
        };

        //save user to state service
        this.userStateService.setCurrentUser(this.user);

        // Verify it was saved
      const saved = this.userStateService.getCurrentUser();
      console.log('Verified saved user:', saved?.id);


        // Update URL to include user ID for the detail page itself
        this.router.navigate(['/user', this.user.id], { 
          replaceUrl: true 
        });

        this.isLoading = false;
        this.cdr.detectChanges(); // Trigger change detection after data loads
      },
      error: (error) => {
        console.error('Error loading user details:', error);
        this.errorMessage = 'Failed to load user details.';
        this.isLoading = false;
        this.cdr.detectChanges(); // Trigger change detection on error too
      }
    });
  }

  onSubmit(): void {
    if (this.validateForm()) {
      this.isSaving = true;

      // Create user details object for the API
      const userDetails = {
        userId: this.user.id,
        phone: this.user.phone?.trim() || '',
        address: this.user.address?.trim() || '',
        cityId: this.user.cityId, //sends city id
        state: this.user.state?.trim() || '',
        country: this.user.country?.trim() || '',
        postalCode: this.user.postalCode?.trim() || '',
        dateOfBirth: this.user.dateOfBirth,
        role: this.user.role || 'User'
      };

      // Call the new API
      this.userService.updateUserDetails(userDetails).subscribe({
        next: (response: ApiResponse) => {
          alert('User details updated successfully!');
          this.isSaving = false;
          this.router.navigate(['/home']);
        },
        error: (error) => {
          console.error('Error updating user details:', error);
          alert('Failed to update user details. Please try again.');
          this.isSaving = false;
        }
      });
    }
  }

  // Helper method to find city name by ID
  getCityNameById(id?: number): string {
    if (!id) return 'N/A';
    const city = this.cities.find(c => c.id === id);
    return city ? city.name : `City ID: ${id}`;
  }

  onCancel(): void {
    this.router.navigate(['/home']);
  }

  private validateForm(): boolean {
    if (!this.user.name.trim()) {
      alert('Name is required');
      return false;
    }

    if (!this.user.email.trim()) {
      alert('Email is required');
      return false;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.user.email)) {
      alert('Please enter a valid email address');
      return false;
    }

    return true;
  }

  private getEmptyUser(): User {
    return {
      id: 0,
      name: '',
      email: '',
      phone: '',
      address: '',
      cityId: undefined,
      cityName: '',
      state: '',
      country: '',
      postalCode: '',
      dateOfBirth: new Date(),
      role: 'User',
      createdAt: new Date(),
      updatedAt: new Date()
    };
  }

  goBack(): void {
    this.router.navigate(['/home']);
  }

  formatDate(date: Date | undefined): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
  // Helper method to test the form
  testForm(): void {
    console.log('Current form data:', this.user);
    alert('Form data logged to console');
  }

}