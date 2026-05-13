import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

/** Payload shape for the waitlist registration form. */
export interface WaitlistPayload {
  FullName: string;
  Email: string;
  Destination: string;
  GroupSize: number;
}

/** Shape of a successful API response. */
export interface WaitlistResponse {
  message: string;
  id?: string;
}

/**
 * Service responsible for communicating with the waitlist API.
 * Sends registration data and handles HTTP errors gracefully.
 */
@Injectable({ providedIn: 'root' })
export class WaitlistService {
  private readonly apiUrl = '/api/Waitlist/add-to-waitlist';

  constructor(private readonly http: HttpClient) {}

  /**
   * Submits the user's waitlist registration to the backend.
   * @param data - The waitlist form payload
   * @returns Observable of the API response
   */
  joinWaitlist(data: WaitlistPayload): Observable<WaitlistResponse> {
    return this.http
      .post<WaitlistResponse>(this.apiUrl, data)
      .pipe(catchError(this.handleError));
  }

  /**
   * Centralized error handler for HTTP failures.
   * Extracts a user-friendly message from the error response.
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let userMessage = 'Something went wrong. Please try again later.';

    if (error.status === 0) {
      userMessage = 'Unable to reach the server. Please check your connection.';
    } else if (error.status === 409) {
      userMessage = 'This email is already on the waitlist!';
    } else if (error.status >= 400 && error.status < 500) {
      userMessage = error.error?.message ?? 'Invalid request. Please check your input.';
    } else if (error.status >= 500) {
      userMessage = 'Server error. Our team has been notified.';
    }

    return throwError(() => new Error(userMessage));
  }
}
