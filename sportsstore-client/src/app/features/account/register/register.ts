import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AccountService } from '../../../core/services/account-service';
import { ToastService } from '../../../core/services/toast-service';

// Same rules as ASP.NET Identity's defaults in Program.cs:
// at least 6 characters, one lowercase, one uppercase, one digit (symbols not required).
const PASSWORD_PATTERN = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$/;

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html'
})
export class Register {
  private accountService = inject(AccountService);
  private toast = inject(ToastService);
  private router = inject(Router);

  form = inject(FormBuilder).nonNullable.group({
    displayName: ['', [Validators.required, Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.pattern(PASSWORD_PATTERN)]]
  });

  submitting = signal(false);
  error = signal<string | null>(null);

  showError(field: 'displayName' | 'email' | 'password') {
    const control = this.form.controls[field];
    return control.invalid && control.touched;
  }

  onSubmit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.accountService.register(this.form.getRawValue()).subscribe({
      next: user => {
        this.toast.show(`Welcome to SportsStore, ${user.displayName}!`);
        this.router.navigateByUrl('/');
      },
      error: (err: HttpErrorResponse) => {
        // The API sends { statusCode, message } — e.g. "Email address is in use".
        this.error.set(err.error?.message ?? 'Registration failed. Please check your details.');
        this.submitting.set(false);
      }
    });
  }
}
