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

  protected readonly title = 'Market';

  constructor() {
    // Initialize the translate service
    this.translate.addLangs(['en', 'bs']);
    this.translate.setFallbackLang('bs');

    // Load the language from localStorage or use the default
    const savedLang = localStorage.getItem('language') || 'bs';

    this.translate.use(savedLang).subscribe({
      error: (error) => {
        console.error(`Error loading translations (/i18n/${savedLang}.json):`, error);
      }
    });
  }
}
