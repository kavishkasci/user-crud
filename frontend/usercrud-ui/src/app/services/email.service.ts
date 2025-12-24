import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { EmailRequest, EmailHistory, EmailResponse, EmailTemplate } from '../models/email.model';

@Injectable({
    providedIn: 'root'
})
export class EmailService {
    private baseUrl = 'http://localhost:5163/api/email';

    constructor(private http: HttpClient) { }

    private getHeaders(): HttpHeaders {
        return new HttpHeaders({
            'Content-Type': 'application/json'
        });
    }

    private getMultipartHeaders(): HttpHeaders {
        //for file uplaods let browser set content type automativcally
        return new HttpHeaders();
    }

    //send basic email
    sendEmail(email: EmailRequest): Observable<EmailResponse> {
        console.log('EmailService: Sending email', email);
        return this.http.post<EmailResponse>(`${this.baseUrl}/send`, email, {
            headers: this.getHeaders()
        }).pipe(
            tap(response => console.log('EmailService: Email sent response:', response)),
            catchError(error => {
                console.error('EmailService: Error sending email:', error);
                return throwError(() => error);
            })
        );
    }

    //send mail with files atached (using FormData)
    sendEmailWithAttachments(email: EmailRequest, files: File[]): Observable<EmailResponse> {
        const formData = new FormData();

        //add email data as json string
        formData.append('emailData', JSON.stringify({
            to: email.to,
            cc: email.cc,
            bcc: email.bcc,
            subject: email.subject,
            body: email.body,
            isHtml: email.isHtml
        }));

        //add files
        files.forEach((file, index) => {
            formData.append(`attachments`, file, file.name);
        });

        return this.http.post<EmailResponse>(`${this.baseUrl}/send-with-attachments`, formData).pipe(
            tap(response => console.log('EmailService: Email with attachments sent:', response)),
            catchError(error => {
                console.error('EmailService: Error sending email with attachments:', error);
                return throwError(() => error);
            })
        );
    }

    //get email templates
    getTemplates(): Observable<EmailTemplate[]> {
        return this.http.get<EmailTemplate[]>(`${this.baseUrl}/templates`).pipe(
            catchError(error => {
                console.error('EmailService: Error fetching templates:', error);
                return throwError(() => error);
            })
        );
    }

    //get email history
    getEmailHistory(): Observable<EmailHistory[]> {
        return this.http.get<EmailHistory[]>(`${this.baseUrl}/history`).pipe(
            catchError(error => {
                console.error('EmailService: Error fetching email history:', error);
                return throwError(() => error);
            })
        );
    }

    //test email service sonn
    testConnection(): Observable<{success: boolean, message: string}> {
        return this.http.get<{success: boolean, message: string}>(`${this.baseUrl}/test`).pipe(
            catchError(error => {
                console.error('EmailService: Error testing connection:', error);
                return throwError(() => error);
            })
        );
    }
}