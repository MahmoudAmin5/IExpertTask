import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import { WaitlistService, WaitlistPayload } from './services/waitlist.service';

/** Available destination options for the waitlist form. */
interface DestinationOption {
  value: string;
  label: string;
  emoji: string;
}

/** Feature highlight displayed in the features section. */
interface Feature {
  emoji: string;
  title: string;
  description: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent implements OnInit {
  /** Reactive form group for the waitlist registration. */
  waitlistForm!: FormGroup;

  /** Tracks whether the form is currently submitting. */
  isSubmitting = false;

  /** Tracks whether the form was submitted successfully. */
  isSubmitted = false;

  /** Stores error messages from failed submissions. */
  errorMessage = '';

  /** Name submitted by the user — displayed in success state. */
  submittedName = '';

  /** Destination options for the dropdown. */
  readonly destinations: DestinationOption[] = [
    { value: 'europe', label: 'Europe', emoji: '🏰' },
    { value: 'asia', label: 'Asia', emoji: '🏯' },
    { value: 'americas', label: 'Americas', emoji: '🗽' },
    { value: 'other', label: 'Other', emoji: '🌍' },
  ];

  /** Feature highlights for the features section. */
  readonly features: Feature[] = [
    {
      emoji: '🧠',
      title: 'Smart Itineraries',
      description:
        'AI-powered trip planning that adapts to your style, pace, and budget in real-time.',
    },
    {
      emoji: '💎',
      title: 'Exclusive Deals',
      description:
        'Members-only pricing on flights, hotels, and experiences you won\'t find anywhere else.',
    },
    {
      emoji: '🛡️',
      title: '24/7 Support',
      description:
        'Round-the-clock assistance from travel experts wherever your journey takes you.',
    },
  ];

  constructor(
    private readonly fb: FormBuilder,
    private readonly waitlistService: WaitlistService
  ) {}

  ngOnInit(): void {
    this.waitlistForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      preferredDestination: ['', [Validators.required]],
      groupSize: [1, [Validators.required, Validators.min(1)]],
    });
  }

  /** Convenience getter for template access to form controls. */
  get f() {
    return this.waitlistForm.controls;
  }

  /** Scrolls the waitlist form section smoothly into view. */
  scrollToForm(): void {
    const el = document.getElementById('waitlist-form');
    el?.scrollIntoView({ behavior: 'smooth', block: 'center' });
  }

  /** Handles form submission — validates, sends to API, manages state. */
  onSubmit(): void {
    if (this.waitlistForm.invalid) {
      this.waitlistForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const formValue = this.waitlistForm.getRawValue();
    const payload: WaitlistPayload = {
      FullName: formValue.fullName,
      Email: formValue.email,
      Destination: formValue.preferredDestination,
      GroupSize: formValue.groupSize,
    };

    this.waitlistService.joinWaitlist(payload).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.isSubmitted = true;
        this.submittedName = payload.FullName;
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMessage = err.message;
      },
    });
  }
}
