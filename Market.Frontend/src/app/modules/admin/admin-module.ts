import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {AdminDashboardComponent} from './admin-dashboard/admin-dashboard.component';
import {ProductsComponent} from './catalogs/products/products.component';
import {ProductsAddComponent} from './catalogs/products/products-add/products-add.component';
import {ProductsEditComponent} from './catalogs/products/products-edit/products-edit.component';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {SharedModule} from '../shared/shared-module';
import {AccountModule} from '../account/account-module';
import { OrderDetailsDialogComponent } from './orders/admin-orders-details-dialog/order-details-dialog.component';
import { ChangeStatusDialogComponent } from './orders/change-status-dialog/change-status-dialog.component';
import { ProductImageComponent } from './catalogs/products/product-image/product-image.component';
import { OrderEditComponent } from './orders/order-edit/order-edit.component';
import { ProductAutocompleteComponent } from './orders/order-edit/product-autocomplete/product-autocomplete.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { PaymentTransactionsComponent } from './payment-transactions/payment-transactions.component';
import { PaymentTransactionsAddComponent } from './payment-transactions/payment-transactions-add/payment-transactions-add.component';
import { PaymentTransactionsEditComponent } from './payment-transactions/payment-transactions-edit/payment-transactions-edit.component';
import { PaymentTransactionReportDialogComponent } from './payment-transactions/payment-transaction-report-dialog/payment-transaction-report-dialog.component';
import { AcquisitionRequestsComponent } from './acquisition-requests/acquisition-requests.component';
import { AcquisitionRequestsAddComponent } from './acquisition-requests/acquisition-requests-add/acquisition-requests-add.component';
import { AcquisitionRequestsEditComponent } from './acquisition-requests/acquisition-requests-edit/acquisition-requests-edit.component';
import { AcquisitionRequestReportDialogComponent } from './acquisition-requests/acquisition-request-report-dialog/acquisition-request-report-dialog.component';
import { AcquisitionRequestImportResultDialogComponent } from './acquisition-requests/acquisition-request-import-result-dialog/acquisition-request-import-result-dialog.component';
import { AcquisitionRequestFormWizardComponent } from './acquisition-requests/acquisition-request-form-wizard/acquisition-request-form-wizard.component';
import { ProductStatusHistoriesComponent } from './product-status-histories/product-status-histories.component';
import { ProductStatusHistoryDetailsDialogComponent } from './product-status-histories/product-status-history-details-dialog/product-status-history-details-dialog.component';
import { NotificationsComponent } from './notifications/notifications.component';
import { RefundRequestsComponent } from './refund-requests/refund-requests.component';
import { RefundRequestReportDialogComponent } from './refund-requests/refund-request-report-dialog/refund-request-report-dialog.component';


@NgModule({
  declarations: [
    AdminDashboardComponent,
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    AdminLayoutComponent,
    AdminOrdersComponent,
    OrderDetailsDialogComponent,
    ChangeStatusDialogComponent,
    ProductImageComponent,
    OrderEditComponent,
    ProductAutocompleteComponent,
    ExchangeRatesComponent,
    AdminSettingsComponent,
    PaymentTransactionsComponent,
    PaymentTransactionsAddComponent,
    PaymentTransactionsEditComponent,
    PaymentTransactionReportDialogComponent,
    AcquisitionRequestsComponent,
    AcquisitionRequestsAddComponent,
    AcquisitionRequestsEditComponent,
    AcquisitionRequestReportDialogComponent,
    AcquisitionRequestImportResultDialogComponent,
    AcquisitionRequestFormWizardComponent,
    ProductStatusHistoriesComponent,
    ProductStatusHistoryDetailsDialogComponent,
    NotificationsComponent,
    RefundRequestsComponent,
    RefundRequestReportDialogComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    // "Moj profil" (/admin/profile) — the same page as /client/profile
    AccountModule,
  ]
})
export class AdminModule { }
