import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { User } from '../models/user.model';

@Injectable ({
    providedIn: 'root'
})

export class UserStateService {
    private currentUserSubject = new BehaviorSubject<User | null>(null);
    currentUser$ = this.currentUserSubject.asObservable();
    private lastUserId: number = 0;

    setCurrentUser(user: User): void {
        this.currentUserSubject.next(user);
        this.lastUserId = user.id;
        // store in local storage for refresh persistence, optional
        //localStorage.setItem('currentUser', JSON.stringify(user));
    }

    getCurrentUser(): User | null {
        return this.currentUserSubject.value;
        //const subjectUser = this.currentUserSubject.value;
        //if(subjectUser) return subjectUser;

        //const storedUser = localStorage.getItem('currentUser');
        //return storedUser ? JSON.parse(storedUser) : null;                               
    }

     getCurrentUserId(): number {
        return this.currentUserSubject.value?.id || 0;
    }

    clearCurrentUser(): void {
        this.currentUserSubject.next(null);
        this.lastUserId = 0;
        //localStorage.removeItem('currentUser');
    }

    // Check if theres's a different user
    hasDifferentUser(newUserId: number): boolean {
        return this.lastUserId !== 0 && this.lastUserId !== newUserId;
    }

}