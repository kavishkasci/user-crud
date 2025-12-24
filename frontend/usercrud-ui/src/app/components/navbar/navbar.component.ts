import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd } from  '@angular/router';
import { UserStateService } from '../../services/user-state.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule] , 
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  hasCurrentUser: boolean = false;
  currentUserId: number = 0;
  currentUserName: string = '';
  currentUser: any = null;
  currentPath: string = ''; 

  constructor(
    private router: Router,
    private userStateService: UserStateService
  ) {
    // Track route changes
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: NavigationEnd) => {
      this.currentPath = event.url;
      
      // Clear user state when navigating to home
      if ((event.url === '/' || event.url === '/home') && 
          !this.currentPath.includes('/user/') && 
          !this.currentPath.includes('/profile/')) {
        this.userStateService.clearCurrentUser();
      }
      this.checkCurrentUser();
    });

  }

  ngOnInit(): void {
    this.checkCurrentUser();
    
    // Subscribe to user changes
    this.userStateService.currentUser$.subscribe(user => {
      this.checkCurrentUser();
    });
  }

  checkCurrentUser(): void {
    const user = this.userStateService.getCurrentUser();
    this.hasCurrentUser = !!user;
    this.currentUserId = user?.id || 0;
    this.currentUserName = user?.name || '';
  }

  navigateToProfile(): void {
     if (!this.hasCurrentUser) {
      return;
    }
    const user = this.userStateService.getCurrentUser();

    // this.router.navigate(['/profile', this.currentUserId], {
    //   state: { user: this.currentUser } // Pass user directly
    // });
     if (user && user.id) {
      this.router.navigate(['/profile', user.id], {
        state: { user: user }
      });
    }
  }
}
