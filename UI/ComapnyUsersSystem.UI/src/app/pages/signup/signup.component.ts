import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../Services/auth.service';
import { UserService } from '../../Services/user.service';

@Component({
  selector: 'app-signup',
  imports: [RouterModule, FormsModule, CommonModule, ReactiveFormsModule],
  templateUrl: './signup.component.html',
  styleUrl: './signup.component.css',
})
export class SignupComponent {
  logoUrl: string | ArrayBuffer | null = null;
  selectedFile: File | null = null;
  showImagePreview = false;

  signupForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private authServices: AuthService,
    private router: Router,
    private userServices: UserService
  ) {
    this.signupForm = this.fb.group({
      nameAr: ['', Validators.required],
      nameEn: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: [''],
      webSiteUrl: [''],
      logo: [''],
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      this.selectedFile = input.files[0];

      const reader = new FileReader();
      reader.onload = () => {
        this.logoUrl = reader.result;
        this.showImagePreview = false;
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }

  showPreview(): void {
    if (this.logoUrl) {
      this.showImagePreview = true;
    } else {
      alert('Please choose a logo first.');
    }
  }

  onSubmit() {
    if (this.signupForm.invalid) {
      this.signupForm.markAllAsTouched();
      return;
    }

    const formData = new FormData();
    formData.append('NameAr', this.signupForm.get('nameAr')?.value);
    formData.append('NameEn', this.signupForm.get('nameEn')?.value);
    formData.append('Email', this.signupForm.get('email')?.value);
    formData.append('Phone', this.signupForm.get('phone')?.value || '');
    formData.append(
      'WebSiteUrl',
      this.signupForm.get('webSiteUrl')?.value || ''
    );
    if (this.selectedFile) {
      formData.append('Logo', this.selectedFile, this.selectedFile.name);
    }
    console.log(formData);
    this.authServices.signup(formData).subscribe({
      next: (res) => {
        this.userServices.setEmail(this.signupForm.get('email')?.value);
        this.router.navigate(['/otp']);
      },
      error: (err) => {
        console.error('signUp failed', err);
      },
    });
  }
}
