import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { OtpValidationDTO } from '../pages/otp-validation/otp-validation.component';
import { SetPasswordDTO } from '../pages/set-password/set-password.component';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private api: string = environment.apiUrl;
  private userEmail: string | null = null;
  constructor(private http: HttpClient) {}

  setEmail(email: string) {
    this.userEmail = email;
  }
  getEmail(): string {
    if (this.userEmail == null) return '';
    return this.userEmail;
  }
  optValidate(data: OtpValidationDTO) {
    return this.http.post(`${this.api}/Company/validate-otp`, data);
  }
  setPassword(data: SetPasswordDTO) {
    return this.http.post(`${this.api}/Company/set-password`, data);
  }
}
