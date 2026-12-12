import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginValues, RegisterValues, User } from '../../shared/models/user';

@Injectable({ providedIn: 'root' })
export class AccountService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl + 'account/';
  private readonly tokenKey = 'sportsstore-token';

  // null = nobody logged in. The navbar reads this to show "Hi, virat" or Login.
  currentUser = signal<User | null>(null);
  isLoggedIn = computed(() => this.currentUser() !== null);

  // The JWT is kept in the browser's localStorage so it survives a page refresh.
  getToken() {
    return localStorage.getItem(this.tokenKey);
  }

  // POST api/account/login → UserDTO. tap() runs our code on success and passes the value on.
  login(values: LoginValues) {
    return this.http.post<User>(this.baseUrl + 'login', values).pipe(
      tap(user => this.setUser(user))
    );
  }

  // POST api/account/register → UserDTO (the API logs the new user in straight away).
  register(values: RegisterValues) {
    return this.http.post<User>(this.baseUrl + 'register', values).pipe(
      tap(user => this.setUser(user))
    );
  }

  // Called once when the app starts: if a token was saved, ask the API who it belongs to.
  // GET api/account is [Authorize], so the interceptor attaches the token.
  loadCurrentUser() {
    if (!this.getToken()) return;
    this.http.get<User>(this.baseUrl).subscribe({
      next: user => this.setUser(user),
      error: () => this.logout()      // expired or tampered token → forget it
    });
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
    this.currentUser.set(null);
  }

  private setUser(user: User) {
    localStorage.setItem(this.tokenKey, user.token);
    this.currentUser.set(user);
  }
}
