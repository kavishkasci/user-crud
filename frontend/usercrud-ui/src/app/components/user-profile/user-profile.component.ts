import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from  '@angular/router';
import { User, UserWithDetails } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { UserStateService } from '../../services/user-state.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [CommonModule, RouterModule ] , 
  templateUrl: './user-profile.component.html',
  styleUrls: ['./user-profile.component.css']
})
export class ProfileComponent implements OnInit, OnDestroy{
  user: UserWithDetails | null = null;
  isLoading: boolean = false;
  errorMessage: string = '';
  userId: number = 0;

  private routeSub!: Subscription;
  private stateSub!: Subscription;


  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userService: UserService,
    private userStateService: UserStateService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    // Listen to route changes
    this.routeSub = this.route.params.subscribe(params => {
      const routeUserId = +params['id'];
      
      if (routeUserId && routeUserId > 0) {
        this.userId = routeUserId;
        
        // Get current state user
        const stateUser = this.userStateService.getCurrentUser();
        
        // Check if we need to load
        if (!stateUser || stateUser.id !== this.userId) {
          this.loadUserProfile(this.userId);
        } else if (stateUser.id === this.userId && !this.user) {
          // State matches but we don't have user data yet
          this.loadUserProfile(this.userId);
        } else {
          console.log(' Already have correct user data');
        }
      } else {
        this.loadUserFromState();
      }
    });
    
    // Listen to state changes
    this.stateSub = this.userStateService.currentUser$.subscribe(user => {
      // Only update if we don't already have a user
      if (user && !this.user) {
        this.userId = user.id;
        this.loadUserProfile(user.id);
      }
    });
  }

  loadUserFromState(): void {
    const user = this.userStateService.getCurrentUser();
    
    if (user && user.id) {
      this.userId = user.id;
      this.loadUserProfile(this.userId);
    } else {
      this.errorMessage = 'No user selected. Please view a user\'s details first.';
      this.cdr.detectChanges();
    }
  }

  ngOnDestroy(): void {
    if (this.routeSub) this.routeSub.unsubscribe();
    if (this.stateSub) this.stateSub.unsubscribe();
  }

  loadFromStateService(): void {
    const user = this.userStateService.getCurrentUser();
    if (user && user.id) {
      this.userId = user.id;
      this.loadUserProfile(this.userId);
    } else {
      this.errorMessage = 'No user selected. Please view a user\'s details first.';
    }
  }

  loadUserProfile(userId: number): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.userService.getUserWithDetails(userId).subscribe({
      next: (userData: UserWithDetails) => {                  
        this.user = userData;
        this.isLoading = false;
        this.cdr.detectChanges();

        const userForState: User = {
        id: userData.userId,
        name: userData.name,
        email: userData.email,
        role: userData.role,
        phone: userData.phone,
        address: userData.address,
        cityId: userData.cityId,
        cityName: userData.cityName,
        state: userData.state,
        country: userData.country,
        postalCode: userData.postalCode,
        dateOfBirth: userData.dateOfBirth
      };
        
        // Update state service with fresh data
        this.userStateService.setCurrentUser(userForState);
      },
      error: (error) => {                     
        this.errorMessage = 'Failed to load user profile';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
