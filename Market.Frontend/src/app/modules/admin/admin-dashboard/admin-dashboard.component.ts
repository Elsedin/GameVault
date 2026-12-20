import { Component } from '@angular/core';

export interface DashboardCard {
  titleKey: string;
  descriptionKey: string;
  icon: string;
  /** Existing admin route, or null for a coming-soon stub */
  link: string | null;
}

/**
 * Shared admin dashboard skeleton (route /admin/dashboard).
 * Placeholder cards only — sales/acquisition widgets come later.
 */
@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss',
})
export class AdminDashboardComponent {
  readonly cards: DashboardCard[] = [
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.ORDERS.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.ORDERS.DESCRIPTION',
      icon: 'receipt_long',
      link: '/admin/orders',
    },
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.PAYMENTS.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.PAYMENTS.DESCRIPTION',
      icon: 'payments',
      link: '/admin/payment-transactions',
    },
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.CATALOG.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.CATALOG.DESCRIPTION',
      icon: 'inventory_2',
      link: '/admin/products',
    },
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.ACQUISITIONS.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.ACQUISITIONS.DESCRIPTION',
      icon: 'local_shipping',
      link: null,
    },
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.LICENSES.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.LICENSES.DESCRIPTION',
      icon: 'vpn_key',
      link: null,
    },
    {
      titleKey: 'ADMIN_DASHBOARD.CARDS.APPROVALS.TITLE',
      descriptionKey: 'ADMIN_DASHBOARD.CARDS.APPROVALS.DESCRIPTION',
      icon: 'fact_check',
      link: null,
    },
  ];
}
