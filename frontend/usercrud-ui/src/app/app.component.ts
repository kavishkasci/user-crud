import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; //added changedetector
import { CommonModule } from '@angular/common';
//import { UserFormComponent } from './components/user-form/user-form.component';
//import { UserTableComponent } from './components/user-table/user-table.component';
import { UserService } from './services/user.service';
import { User, ApiResponse } from './models/user.model';
import { Router, RouterModule } from '@angular/router';

import { NavigationStart, NavigationEnd } from '@angular/router';



@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  constructor(private router: Router) {
    // Log all navigation events
    this.router.events.subscribe(event => {
      if (event instanceof NavigationStart) {
        console.log('Navigation started to:', event.url);
      }
      if (event instanceof NavigationEnd) {
        console.log('Navigation ended to:', event.url);
      }
    });
  }
}

