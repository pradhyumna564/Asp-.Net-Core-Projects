import { Routes } from '@angular/router';
import { Shop } from './features/shop/shop';
import { ProductDetails } from './features/product-details/product-details';
import { Basket } from './features/basket/basket';
import { Login } from './features/account/login/login';
import { Register } from './features/account/register/register';

// URL → which component appears inside <router-outlet> in app.html. Checked top to bottom.
export const routes: Routes = [
  { path: '', component: Shop },
  { path: 'shop/:id', component: ProductDetails },
  { path: 'basket', component: Basket },
  { path: 'account/login', component: Login },
  { path: 'account/register', component: Register },
  { path: '**', redirectTo: '' }      // any unknown URL → back to the shop (must be last)
];
