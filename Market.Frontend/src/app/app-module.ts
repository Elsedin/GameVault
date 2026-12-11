import {
  DEFAULT_CURRENCY_CODE,
  LOCALE_ID,
  NgModule,
  provideBrowserGlobalErrorListeners,
  provideZoneChangeDetection
} from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {HttpClient, provideHttpClient, withInterceptors} from '@angular/common/http';
import { DateAdapter, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from '@angular/material/core';

import { AppRoutingModule } from './app-routing-module';
import { AppComponent } from './app.component';
import {authInterceptor} from './core/interceptors/auth-interceptor.service';
import {loadingBarInterceptor} from './core/interceptors/loading-bar-interceptor.service';
import {errorLoggingInterceptor} from './core/interceptors/error-logging-interceptor.service';
import {TranslateLoader, TranslateModule} from '@ngx-translate/core';
import {CustomTranslateLoader} from './core/services/custom-translate-loader';
import {materialModules} from './modules/shared/material-modules';
import {SharedModule} from './modules/shared/shared-module';
import { APP_LOCALE, BS_DATE_FORMATS, BsDateAdapter, registerAppLocale } from './core/locale/app-locale';

// Data for bs-BA (decimal comma, month names, "KM") – before the first formatting
registerAppLocale();

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: (http: HttpClient) => new CustomTranslateLoader(http),
        deps: [HttpClient]
      }
    }),
    SharedModule,
    materialModules,
  ],
  providers: [
    provideBrowserGlobalErrorListeners(),
    // The application uses zone.js (loaded via "polyfills" in angular.json)
    provideZoneChangeDetection(),
    provideHttpClient(
      // Order matters: a request passes through the interceptors in this order,
      // and the response/error in reverse (errorLogging is the first to see an error from the server).
      withInterceptors([
        loadingBarInterceptor,
        authInterceptor,
        errorLoggingInterceptor
      ])
    ),

    // === Localization (see core/locale/app-locale.ts) ===
    // DatePipe/DecimalPipe/CurrencyPipe format using bs-BA: 1.234,56 KM
    { provide: LOCALE_ID, useValue: APP_LOCALE },
    // {{ amount | currency }} without a currency code → KM
    { provide: DEFAULT_CURRENCY_CODE, useValue: 'BAM' },
    // mat-datepicker: Bosnian month names, Monday as the first day, field "19.10.2026".
    // The adapter is provided ONLY here (root). That is why MatNativeDateModule is not in material-modules.ts:
    // a lazy module that imported it would get its own NativeDateAdapter instead of this one.
    { provide: MAT_DATE_LOCALE, useValue: APP_LOCALE },
    { provide: DateAdapter, useClass: BsDateAdapter },
    { provide: MAT_DATE_FORMATS, useValue: BS_DATE_FORMATS },
  ],
  exports: [
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
