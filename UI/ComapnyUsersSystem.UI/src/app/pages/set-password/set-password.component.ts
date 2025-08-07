import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { UserService } from '../../Services/user.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-set-password',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './set-password.component.html',
  styleUrl: './set-password.component.css',
})
export class SetPasswordComponent implements OnInit {
  passwordForm!: FormGroup;
  constructor(
    private fb: FormBuilder,
    private userServices: UserService,
    private router: Router
  ) {
    this.passwordForm = this.fb.group(
      {
        newPassword: ['', Validators.required],
        confirmPassword: ['', [Validators.required]],
      },
      { validators: this.passwordMatchValidator }
    );
  }

  ngOnInit(): void {
    if (this.userServices.getEmail() == '') {
      this.router.navigateByUrl('signup');
    }
  }

  passwordMatchValidator(control: AbstractControl) {
    const password = control.get('newPassword');
    const confirmPassword = control.get('confirmPassword');

    if (password?.value !== confirmPassword?.value) {
      return { passwordMismatch: true };
    }
    return null;
  }
  onSubmit() {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }
    const setPasswordDto: SetPasswordDTO = {
      email: this.userServices.getEmail(),
      password: this.passwordForm.value.confirmPassword,
    };
    this.userServices.setPassword(setPasswordDto).subscribe({
      next: (res) => {
        this.router.navigateByUrl('login');
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
}

export interface SetPasswordDTO {
  email: string;
  password: string;
}
