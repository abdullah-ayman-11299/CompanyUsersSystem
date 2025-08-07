import { HttpClient, HttpResponse, HttpStatusCode } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../Services/auth.service';
import { LoginResponseDTO } from '../home/home.component';

@Component({
  selector: 'app-login',
  imports: [RouterModule, FormsModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  loginForm: FormGroup;
  constructor(
    private router: Router,
    private authServices: AuthService,
    private fb: FormBuilder
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
    });
  }
  onLogin() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const loginDto: LoginDTO = {
      email: this.loginForm.value.email,
      password: this.loginForm.value.password,
    };

    this.authServices.login(loginDto).subscribe({
      next: (res) => {
        const user: LoginResponseDTO = res as LoginResponseDTO;
        const token = user.token;
        this.authServices.saveToken(token);
        this.authServices.setCurrentUser(user);
        this.router.navigate(['/home']);
      },
      error: (err) => {
        console.error('Login failed', err);
      },
    });
  }
}

export interface LoginDTO {
  email: string;
  password: string;
}
