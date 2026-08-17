import {
  Component,
  inject
} from '@angular/core';

import {
  FormsModule
} from '@angular/forms';

import {
  ActivatedRoute,
  Router
} from '@angular/router';

import {
  AuthService
} from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css'
})

export class Login {
  private readonly authService =
    inject(AuthService);

  private readonly router =
    inject(Router);

  private readonly route =
    inject(ActivatedRoute);

  username = '';
  password = '';
  errorMessage = '';

  login(): void {
    this.errorMessage = '';

    const successful =
      this.authService.login(
        this.username,
        this.password
      );

    if (!successful) {
      this.errorMessage =
        'Username and password are required.';

      return;
    }

    const returnUrl =
      this.route.snapshot.queryParamMap.get(
        'returnUrl'
      ) ?? '/products';

    this.router.navigateByUrl(returnUrl);
  }
}