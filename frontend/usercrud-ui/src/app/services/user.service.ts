import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { User, ApiResponse, UserWithDetails, City } from '../models/user.model';

// for errors
import { tap, catchError } from 'rxjs/operators';
import { throwError } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class UserService {
    private apiUrl = 'http://localhost:5163/api/users';
    private userDetailsUrl = 'http://localhost:5163/api/userdetails'; // NEW

    constructor(private http: HttpClient) { }

    // Headers for JSON
    private getHeaders() {
        return new HttpHeaders({
            'Content-Type': 'application/json'
        });
    }

    /*// Get all users
    getAllUsers(): Observable<User[]> {
      return this.http.get<User[]>(this.apiUrl);
    }*/

    getAllUsers(): Observable<User[]> {
        console.log('UserService: Making GET request to', this.apiUrl);
        return this.http.get<User[]>(this.apiUrl)
            .pipe(
                tap(data => console.log('UserService: Response received:', data)),
                catchError(error => {
                    console.error('UserService: API Error:', error);
                    return throwError(() => error);
                })
            );
    }

    // Get user by ID
    getUserById(id: number): Observable<User> {
        return this.http.get<User>(`${this.apiUrl}/${id}`);
    }

    // NEW: Get user with details
    getUserWithDetails(id: number): Observable<UserWithDetails> {
        console.log(`UserService: Getting user with details for ID ${id}`);
        return this.http.get<UserWithDetails>(`${this.userDetailsUrl}/${id}`)
            .pipe(
                tap(data => console.log('UserService: User details received:', data)),
                catchError(error => {
                    console.error('UserService: Error fetching user details:', error);
                    return throwError(() => error);
                })
            );
    }

    // Create new user
    createUser(user: User): Observable<ApiResponse> {
        return this.http.post<ApiResponse>(this.apiUrl, user, { headers: this.getHeaders() });
    }

    // Update existing user
    updateUser(id: number, user: User): Observable<ApiResponse> {
        return this.http.put<ApiResponse>(`${this.apiUrl}/${id}`, user, { headers: this.getHeaders() });
    }

    // NEW: Update user details
    updateUserDetails(userDetails: any): Observable<ApiResponse> {
        const userId = userDetails.userId || userDetails.UserId;
        console.log(`UserService: Updating details for user ${userId}`, userDetails);
        return this.http.put<ApiResponse>(`${this.userDetailsUrl}/${userId}`, userDetails, { headers: this.getHeaders() });
    }

    // NEW: Create user details
    createUserDetails(userDetails: any): Observable<ApiResponse> {
        console.log('UserService: Creating user details', userDetails);
        return this.http.post<ApiResponse>(this.userDetailsUrl, userDetails, { headers: this.getHeaders() });
    }

    // Delete user
    deleteUser(id: number): Observable<ApiResponse> {
        return this.http.delete<ApiResponse>(`${this.apiUrl}/${id}`);
    }

    //get cities
    getCities(): Observable<City[]> {
        return this.http.get<City[]>('http://localhost:5163/api/userdetails/cities')
            .pipe(
                tap(cities => console.log('Cities loaded from API:', cities)),
                catchError(error => {
                    console.error('Error fetching cities:', error);
                    // Return fallback cities
                    return of([
                        { id: 1, name: 'Colombo' },
                        { id: 2, name: 'Kandy' },
                        { id: 3, name: 'Galle' },
                        { id: 4, name: 'Matara' },
                        { id: 5, name: 'Jaffna' }
                    ]);
                })
            );
    }
}