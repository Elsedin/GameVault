import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PublicLayoutComponent } from './public-layout/public-layout.component';
import { LandingComponent } from './landing/landing.component';
import { SearchProductsComponent } from './search-products/search-products.component';
import { CartPageComponent } from './cart-page/cart-page.component';
import { CheckoutComponent } from './checkout/checkout.component';
import { ConverterComponent } from './converter/converter.component';
import { ProductDetailsComponent } from './product-details/product-details.component';
import { myAuthData, myAuthGuard } from '../../core/guards/my-auth-guard';

const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    // children are rendered in <router-outlet> inside PublicLayoutComponent
    children: [
      {
        path: '',
        component: LandingComponent
      },
      {
        path: 'search',
        component: SearchProductsComponent
      },
      {
        path: 'products/:id',
        component: ProductDetailsComponent
      },
      {
        // Legacy /products URLs redirect to catalog search.
        path: 'products',
        redirectTo: 'search',
        pathMatch: 'full'
      },
      {
        path: 'cart',
        component: CartPageComponent
      },
      {
        // the only public page that requires sign-in: the guard is only on this route
        // (signed out → /auth/login?returnUrl=/checkout → back here)
        path: 'checkout',
        component: CheckoutComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true })
      },
      {
        path: 'converter',
        component: ConverterComponent
      },
      // later it can also look like this:
      // { path: 'about', component: AboutComponent },
      // { path: 'contact', component: ContactComponent },

      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule {}
