import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminDashboardComponent } from './admin-dashboard/admin-dashboard.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {MyProfileComponent} from '../account/my-profile/my-profile.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {OrderEditComponent} from './orders/order-edit/order-edit.component';
import {ExchangeRatesComponent} from './finance/exchange-rates/exchange-rates.component';
import {unsavedChangesGuard} from '../shared/guards/unsaved-changes.guard';
import { PaymentTransactionsComponent } from './payment-transactions/payment-transactions.component';
import { PaymentTransactionsAddComponent } from './payment-transactions/payment-transactions-add/payment-transactions-add.component';
import { PaymentTransactionsEditComponent } from './payment-transactions/payment-transactions-edit/payment-transactions-edit.component';
import { AcquisitionRequestsComponent } from './acquisition-requests/acquisition-requests.component';
import { AcquisitionRequestsAddComponent } from './acquisition-requests/acquisition-requests-add/acquisition-requests-add.component';
import { AcquisitionRequestsEditComponent } from './acquisition-requests/acquisition-requests-edit/acquisition-requests-edit.component';
import { ProductStatusHistoriesComponent } from './product-status-histories/product-status-histories.component';
import { NotificationsComponent } from './notifications/notifications.component';
import { RefundRequestsComponent } from './refund-requests/refund-requests.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // DASHBOARD
      {
        path: 'dashboard',
        component: AdminDashboardComponent,
      },

      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },
      {
        path: 'product-status-histories',
        component: ProductStatusHistoriesComponent,
      },
      {
        path: 'notifications',
        component: NotificationsComponent,
      },

      // ORDERS
      {
        path: 'orders',
        component: AdminOrdersComponent,
      },
      {
        // canDeactivate: asks before leaving a page with unsaved changes
        path: 'orders/:id/edit',
        component: OrderEditComponent,
        canDeactivate: [unsavedChangesGuard],
      },

      // PAYMENT TRANSACTIONS
      {
        path: 'payment-transactions',
        component: PaymentTransactionsComponent,
      },
      {
        path: 'payment-transactions/add',
        component: PaymentTransactionsAddComponent,
      },
      {
        path: 'payment-transactions/:id/edit',
        component: PaymentTransactionsEditComponent,
      },
      {
        path: 'refund-requests',
        component: RefundRequestsComponent,
      },

      // ACQUISITION REQUESTS
      {
        path: 'acquisition-requests',
        component: AcquisitionRequestsComponent,
      },
      {
        path: 'acquisition-requests/add',
        component: AcquisitionRequestsAddComponent,
      },
      {
        path: 'acquisition-requests/:id/edit',
        component: AcquisitionRequestsEditComponent,
      },

      // FINANCE
      {
        path: 'exchange-rates',
        component: ExchangeRatesComponent,
      },

      // APPLICATION SETTINGS (empty page — your application's settings go here)
      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      // MY PROFILE (the same page as /client/profile, declared in AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },

      // default admin route → /admin/dashboard
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
