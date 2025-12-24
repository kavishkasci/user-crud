import { Component, OnInit, ChangeDetectorRef } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { EmailService } from "../../services/email.service";
import { EmailRequest, EmailResponse } from "../../models/email.model";

@Component({
    selector: 'app-user-email',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './user-email.component.html',
    styleUrls: ['./user-email.component.css']
})

export class UserEmailComponent implements OnInit {
    emailRequest: EmailRequest = {
        to: [''],
        cc: [],
        bcc: [],
        subject: '',
        body: '',
        isHtml: false,
        attachments: []
    };

    selectedFiles: File[] = [];
    isSending = false;
    responseMessage = '';
    isSuccess = false;
    showCc = false;
    showBcc = false;
    isHtmlMode = false;

    constructor(
        private emailService: EmailService,
        private cdr: ChangeDetectorRef
    ) { }

    ngOnInit(): void {

    }

    addRecipient(field: 'to' | 'cc' | 'bcc'): void {
        if (!this.emailRequest[field]) {
            this.emailRequest[field] = [];
        }
        this.emailRequest[field]?.push('');
    }

    removeRecipient(field: 'to' | 'cc' | 'bcc', index: number): void {
        //splice used to modify array (delete, add, replace)
        this.emailRequest[field]?.splice(index, 1); //remove exactly 1 email from array at position 'index'
    }

    onFileSelected(event: Event): void {
        const input = event.target as HTMLInputElement;
        if (input.files) {
            this.selectedFiles = Array.from(input.files);
        }
    }

    removeFile(index: number): void {
        this.selectedFiles.splice(index, 1);
    }

    sendEmail(): void {
        if (!this.validateEmail()) {
            return;
        }

        this.isSending = true;
        this.responseMessage = '';

        this.emailRequest.isHtml = this.isHtmlMode;

        this.emailRequest.to = this.emailRequest.to.filter(email => email.trim() !== '');
        if (this.emailRequest.cc) {
            this.emailRequest.cc = this.emailRequest.cc.filter(email => email.trim() !== '');
        }

        if (this.emailRequest.bcc) {
            this.emailRequest.bcc = this.emailRequest.bcc.filter(email => email.trim() !== '');
        }

        if (this.selectedFiles.length > 0) {
            //send with attachments
            this.emailService.sendEmailWithAttachments(this.emailRequest, this.selectedFiles).subscribe({
                next: (response: EmailResponse) => {
                    this.handleResponse(response);
                },
                error: (error) => {
                    this.handleError(error);
                }
            });
        } else {
            //send without attachments
            this.emailService.sendEmail(this.emailRequest).subscribe({
                next: (response: EmailResponse) => {
                    this.handleResponse(response);
                },
                error: (error) => {
                    this.handleError(error);
                }
            });
        }
    }

    private validateEmail(): boolean {
        //validate atleast one recipient
        const validateRecipients = this.emailRequest.to.filter(email => email.trim() !== '' && this.isValidEmail(email));

        if (validateRecipients.length === 0) {
            alert('Please enter atleast one valid recipient.');
            return false;
        }

        //validate email format for all recipients
        const allRecipients = [
            ...this.emailRequest.to, //... combines multiple arrays into one
            ...(this.emailRequest.cc || []),
            ...(this.emailRequest.bcc || [])
        ].filter(email => email.trim() !== '');

        for (const email of allRecipients) {
            if (!this.isValidEmail(email)) {
                alert(`Invalid email format: ${email}`);
                return false;
            }
        }

        if (!this.emailRequest.subject.trim()) {
            alert('Please enter a subject.');
            return false;
        }

        if (!this.emailRequest.body.trim()) {
            alert('Please enter a message.');
            return false;
        }
        return true;
    }

    private isValidEmail(email: string): boolean {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }

    private handleResponse(response: EmailResponse): void {
        this.isSending = false;
        this.isSuccess = response.success;
        this.responseMessage = response.message;
        
        this.cdr.detectChanges();

        if (response.success) {
            //reset form after successs
            setTimeout(() => {
                this.resetForm();
                this.cdr.detectChanges();
            }, 3000);
        }
    }

    private handleError(error: any): void {
        this.isSending = false;
        this.isSuccess = false;
        this.responseMessage = error.error?.message || 'Failed to send email. Please try again';
        this.cdr.detectChanges();
        console.error('Email sending error:', error);
    }

    resetForm(): void {
        this.emailRequest = {
            to: [''],
            cc: [],
            bcc: [],
            subject: '',
            body: '',
            isHtml: false,
            attachments: []
        };
        this.selectedFiles = [];
        this.responseMessage = '';
        this.showCc = false;
        this.showBcc = false;
        this.isHtmlMode = false;
    }

    //convert byte size into human readable filesize
    getFileSize(bytes: number): string {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }
}