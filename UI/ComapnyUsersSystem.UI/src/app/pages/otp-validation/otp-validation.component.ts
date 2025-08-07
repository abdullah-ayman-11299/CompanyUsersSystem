import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../Services/auth.service';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { CommonModule } from '@angular/common';
import { UserService } from '../../Services/user.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-otp-validation',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './otp-validation.component.html',
  styleUrl: './otp-validation.component.css',
})
export class OtpValidationComponent implements OnInit {
  otpForm: FormGroup;

  constructor(
    private userServices: UserService,
    private fb: FormBuilder,
    private router: Router
  ) {
    this.otpForm = this.fb.group({
      otp: ['', [Validators.required, Validators.pattern('^\\d{6}$')]],
    });
  }

  ngOnInit(): void {
    if (this.userServices.getEmail() == '') {
      this.router.navigateByUrl('signup');
    }
  }

  onSubmit(): void {
    if (this.otpForm.invalid) {
      this.otpForm.markAllAsTouched();
      return;
    }
    const otpValDto: OtpValidationDTO = {
      email: this.userServices.getEmail(),
      otp: this.otpForm.value.otp,
    };
    this.userServices.optValidate(otpValDto).subscribe({
      next: (res) => {
        this.router.navigateByUrl('set-password');
      },
      error: (err) => {
        console.log('Invalid OTP');
      },
    });
  }

  resendOtp(event: Event): void {
    event.preventDefault();
  }
}

export interface OtpValidationDTO {
  email: string;
  otp: string;
}
