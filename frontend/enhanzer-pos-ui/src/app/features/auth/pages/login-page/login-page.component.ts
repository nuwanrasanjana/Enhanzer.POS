import { Component, inject } from '@angular/core';
import { FormGroup, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms'
import { AuthService } from '../../services/auth.service';
import { LoginRequest } from '../../models/login-request.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login-page',
  imports: [ReactiveFormsModule],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss',
  standalone: true
})
export class LoginPageComponent {

  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  loginForm: FormGroup;
  isSubmitting = false;
  errorMessage = '';

  constructor() {
    this.loginForm = this.formBuilder.group({
      email: ["", [
        Validators.required,
        Validators.email]
      ],
      password: ["", [Validators.required]]
    })
  }

  onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return
    }
    const loginRequest: LoginRequest = {
      username: this.loginForm.get('email')?.value,
      password: this.loginForm.get('password')?.value
    };
    this.isSubmitting = true;
    this.errorMessage = '';

    this.authService.login(loginRequest).subscribe({
      next: (response) => {
        this.isSubmitting = false;

        if (response.statusCode === 200) {
          console.log("status 200")
          this.router.navigate(['/purchase-bill']);
        } else {
          console.log("status not 200")
          this.errorMessage = response.message || 'Login failed.';
        }
      },

      error: (error) => {
        console.log("error part", error)
        this.isSubmitting = false;
        this.errorMessage =
          'Unable to login. Please check your credentials and try again.';
      }
    });
  }
}
