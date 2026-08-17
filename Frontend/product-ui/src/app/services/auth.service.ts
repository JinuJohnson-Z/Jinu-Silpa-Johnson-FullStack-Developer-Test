import {
  Injectable,
  signal
} from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly authenticated = signal(
    localStorage.getItem('isAuthenticated') === 'true'
  );

  isAuthenticated(): boolean {
    return this.authenticated();
  }

  login(
    username: string,
    password: string
  ): boolean {
    if (
      !username.trim() ||
      !password.trim()
    ) {
      return false;
    }

    /*
     * Demonstration authentication.
     * A production application would call an API
     * and receive a secure token or cookie.
     */
    localStorage.setItem(
      'isAuthenticated',
      'true'
    );

    this.authenticated.set(true);

    return true;
  }

  logout(): void {
    localStorage.removeItem('isAuthenticated');
    this.authenticated.set(false);
  }
}