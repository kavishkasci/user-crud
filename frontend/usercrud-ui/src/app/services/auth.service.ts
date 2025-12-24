import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

export interface LoginCredentials {
    username: string;
    password: string;
}

export interface LoginResponse {
    success: boolean;
    message: string;
    userId?: number;
    role?: string;
    name?: string;
    token?: string;
}

@Injectable({
    providedIn: 'root'
})

export class AuthService {
    private apiUrl = 'http://localhost:5163/api/auth';

    constructor(
        private http: HttpClient,
        private router: Router
    ) {}

    //login method
    login(credentials: LoginCredentials): Observable<LoginResponse> {
        return this.http.post<LoginResponse>(`${this.apiUrl}/login`, credentials)
            .pipe(
                tap(response=> {
                    if(response.success && response.userId && response.role) {
                        localStorage.setItem('currentUser', JSON.stringify({
                            id: response.userId,
                            name: response.name,
                            role: response.role,
                            token: response.token
                        }));
                    }
                })
            );
    }

    //check if user is logged in
    isLoggedIn(): boolean {
        return localStorage.getItem('currentUser') !== null;
    }

    //get current user
    getCurrentUser(): any {
        const user = localStorage.getItem('currentUser');
        return user ? JSON.parse(user) : null;
    }

    //get user role
    getUserRole(): string | null {
        const user = this.getCurrentUser();
        return user?.role || null;
    }

    //logout
    logout(): void {
        localStorage.removeItem('currentUser');
        this.router.navigate(['/login']);
    }

    //check if role is admin
    isAdmin(): boolean {
        return this.getUserRole() == 'Admin';
    }

    //check if role is user
    isUser(): boolean {
        return this.getUserRole() == 'User';
    }
}