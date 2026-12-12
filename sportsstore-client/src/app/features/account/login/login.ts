import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AccountService } from '../../../core/services/account-service';
import { ToastService } from '../../../core/services/toast-service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html'
})
export class Login {
  private accountService = inject(AccountService);
  private toast = inject(ToastService);
  private router = inject(Router);

  // ?returnUrl=/basket in the address bar arrives here (component input binding works for query params too).
  returnUrl = input<string>();

  // The form model: each control has a starting value and its validation rules.
  form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  submitting = signal(false);
  error = signal<string | null>(null);

  // Helper for the template: show a field's error only after the user has touched it.
  showError(field: 'email' | 'password') {
    const control = this.form.controls[field];
    return control.invalid && control.touched;
  }

  onSubmit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();     // reveal all error messages
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.accountService.login(this.form.getRawValue()).subscribe({
      next: user => {
        this.toast.show(`Welcome back, ${user.displayName}!`);
        this.router.navigateByUrl(this.returnUrl() || '/');
      },
      error: (err: HttpErrorResponse) => {
        this.error.set(err.status === 401
          ? 'Invalid email or password.'
          : 'Login failed. Is the API running?');
        this.submitting.set(false);
      }
    });
  }
}
