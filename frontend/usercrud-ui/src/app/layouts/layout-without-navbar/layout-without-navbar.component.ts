import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-layout-without-navbar',
  standalone: true,  // ADD THIS
  imports: [CommonModule, RouterModule],  // ADD IMPORTS
  templateUrl: './layout-without-navbar.component.html'
})
export class LayoutWithoutNavbarComponent {}