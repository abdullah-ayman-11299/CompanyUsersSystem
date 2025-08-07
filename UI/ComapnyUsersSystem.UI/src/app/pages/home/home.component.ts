import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../Services/auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-home',
  imports: [CommonModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
})
export class HomeComponent {
  loginObj: LoginResponseDTO | null = null;
  name: string = 'test';
  constructor(private authServices: AuthService, private router: Router) {
    this.loginObj = this.authServices.getCurrentUser();
    console.log(this.loginObj);
    if (localStorage.getItem('token') == null) {
      this.router.navigateByUrl('/login');
    }
  }
}

export interface LoginResponseDTO {
  nameAr: string;
  nameEn: string;
  email: string;
  phone?: string | null;
  webSiteUrl?: string | null;
  token: string;
}
