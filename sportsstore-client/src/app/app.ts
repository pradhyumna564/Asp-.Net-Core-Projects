import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AccountService } from './core/services/account-service';
import { BasketService } from './core/services/basket-service';
import { ToastService } from './core/services/toast-service';

// The root component: the navbar, toasts and footer that stay on every page.
// The current page is swapped in and out at <router-outlet>.
@Component({
  imports: [RouterOutlet, RouterLink],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App implements OnInit {
  protected accountService = inject(AccountService);
  protected basketService = inject(BasketService);
  protected toastService = inject(ToastService);
  private router = inject(Router);

  protected readonly year = new Date().getFullYear();

  // Runs once when the app starts: restore the logged-in user and the basket from last time.
  ngOnInit() {
    this.accountService.loadCurrentUser();
    this.basketService.loadBasket();
  }

  logout() {
    this.accountService.logout();
    this.toastService.show('You have been logged out.', 'info');
    this.router.navigateByUrl('/');
  }
}
