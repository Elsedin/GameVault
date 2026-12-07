import { Component } from '@angular/core';

/**
 * Public-area layout: header + page (router-outlet) + footer.
 * Add new public pages as children in public-routing-module.ts.
 */
@Component({
  selector: 'app-public-layout',
  standalone: false,
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.scss',
})
export class PublicLayoutComponent {
  currentYear = new Date().getFullYear();
}
