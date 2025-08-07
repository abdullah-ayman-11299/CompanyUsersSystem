import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { LoginDTO } from '../pages/login/login.component';
import { LoginResponseDTO } from '../pages/home/home.component';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private user: LoginResponseDTO | null = null;
  private api: string = environment.apiUrl;

  setCurrentUser(user: LoginResponseDTO) {
    this.user = user;
  }

  getCurrentUser(): LoginResponseDTO | null {
    return this.user;
  }
  constructor(private http: HttpClient) {}

  login(data: LoginDTO) {
    return this.http.post(`${this.api}/Company/login`, data);
  }

  signup(data: FormData) {
    return this.http.post(`${this.api}/Company/singup`, data);
  }
  saveToken(token: string) {
    localStorage.setItem('token', token);
  }
  getToken(): string | null {
    return localStorage.getItem('token');
  }
  logout() {
    localStorage.removeItem('token');
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
