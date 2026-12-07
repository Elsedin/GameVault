import { Component } from '@angular/core';

/**
 * Application settings (route /admin/settings) — intentionally an empty page.
 * Your application's settings go here (e.g. company details, default currency,
 * business rules). Personal details and the password are on the "Moj profil" page (/admin/profile).
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent {}
