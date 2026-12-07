import { Component, inject, OnInit } from '@angular/core';
import { CurrencyService } from '../../../../core/services/currency/currency.service';

/**
 * Currency choice for displaying prices (header of the public area and the client area).
 * The choice is stored in CurrencyService (signal + localStorage); the "money" pipe follows the prices.
 */
@Component({
  selector: 'app-currency-selector',
  standalone: false,
  templateUrl: './currency-selector.component.html',
  styleUrl: './currency-selector.component.scss'
})
export class CurrencySelectorComponent implements OnInit {
  protected currency = inject(CurrencyService);

  ngOnInit(): void {
    this.currency.ensureLoaded();
  }
}
