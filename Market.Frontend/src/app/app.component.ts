import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.scss'
})
export class AppComponent {
  private translate = inject(TranslateService);

  protected readonly title = 'GameVault';

  constructor() {
    // GameVault UI is English-only.
    this.translate.addLangs(['en']);
    this.translate.setFallbackLang('en');
    localStorage.setItem('language', 'en');

    this.translate.use('en').subscribe({
      error: (error) => {
        console.error('Error loading translations (/i18n/en.json):', error);
      }
    });
  }
}
