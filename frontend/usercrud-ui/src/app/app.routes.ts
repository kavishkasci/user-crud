// import { Routes } from '@angular/router';
// //import { AppComponent } from './app.component';
// import { UserDetailComponent } from './components/detail-form/detail-form.component';
// import { HomeComponent } from './components/home/home.component';

// export const routes: Routes = [
//   { path: '', component: HomeComponent },
//   { path: 'user/:id', component: UserDetailComponent },
//   { path: '**', redirectTo: '' }
// ];

import { Routes } from '@angular/router';
import { NavbarComponent } from './components/navbar/navbar.component';
import { HomeComponent } from './components/home/home.component';
import { UserDetailComponent } from './components/detail-form/detail-form.component';
import { ProfileComponent } from './components/user-profile/user-profile.component';

import { LayoutWithNavbarComponent } from './layouts/layout-with-navbar/layout-with-navbar.component';
import { LayoutWithoutNavbarComponent } from './layouts/layout-without-navbar/layout-without-navbar.component';
import { UserLoginComponent } from './components/user-login/user-login.component';
import { AboutComponent } from './components/about/about.component';
import { UserEmailComponent } from './components/user-email/user-email.component';

export const routes: Routes = [
  {
    path: 'email',
    component: LayoutWithNavbarComponent,
    children: [
      { path: '', component: UserEmailComponent }
    ]
  },
  {
    path: '',
    component: UserLoginComponent,
  },
  {
    path: 'login',
    component: UserLoginComponent,
  },
  {
    path: 'home',
    component: LayoutWithNavbarComponent,
    children: [
      { path: '', component: HomeComponent },
      { path: 'home', redirectTo: '', pathMatch: 'full' }
    ]
  },

  // Routes WITH navbar

  {
    path: 'profile/:id',
    component: LayoutWithNavbarComponent,
    children: [
      { path: '', component: ProfileComponent },  // http://localhost:4200/profile
      { path: ':id', component: ProfileComponent }
    ]
  },

  {
    path: 'user',
    component: LayoutWithNavbarComponent,
    children: [
      { path: ':id', component: UserDetailComponent }  // http://localhost:4200/user/123
    ]
  },

    {
    path: 'about',
    component: LayoutWithNavbarComponent,
    children: [
      { path: '', component: AboutComponent }  
    ]
  },

  // Fallback - redirect to home
  {
    path: '**',
    redirectTo: 'login'
  }
];
