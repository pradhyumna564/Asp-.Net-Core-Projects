import { Component, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BasketService } from '../../core/services/basket-service';

@Component({
  selector: 'app-basket',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './basket.html',
  styleUrl: './basket.scss'
})
export class Basket {
  // protected = usable in this component's template, but not from outside the class.
  protected basketService = inject(BasketService);
}
