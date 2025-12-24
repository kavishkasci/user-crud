export interface EmailRequest {
    to: string[];
    cc?: string[];
    bcc?: string[];
    subject: string;
    body: string;
    isHtml: boolean;
    attachments?: Attachment[];
}

export interface Attachment {
    fileName: string;
    contentType: string;
    base64Content: string;
}

export interface EmailResponse {
    success: boolean;
    message: string;
    emailId?: number;
}

export interface EmailTemplate {
    id: number;
    name: string;
    subject: string;
    body: string;
    isHtml: boolean;
}

export interface EmailHistory {
    id: number;
    to: string;
    subject: string;
    status: 'Sent' | 'Failed' | 'Pending';
    sentDate: Date;
    errorMessage?: string;
}