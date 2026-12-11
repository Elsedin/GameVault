import { Component, inject } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { ToasterService } from '../../../core/services/toaster.service';

export type SettingsSectionId =
  | 'general'
  | 'catalog'
  | 'approval'
  | 'acquisition'
  | 'notifications'
  | 'display'
  | 'sales';

interface SettingsNavItem {
  id: SettingsSectionId;
  labelKey: string;
  icon: string;
}

/**
 * Shared admin Settings shell (/admin/settings).
 * Adel: General, Catalog, Approval, Acquisition, Notifications, Display (stub UI).
 * Elsedin: Sales (stub UI — currencies, payment, refund rules).
 * Persistence comes later with feature work.
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent {
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);

  activeSection: SettingsSectionId = 'general';

  readonly navItems: SettingsNavItem[] = [
    { id: 'general', labelKey: 'ADMIN_SETTINGS.NAV.GENERAL', icon: 'tune' },
    { id: 'catalog', labelKey: 'ADMIN_SETTINGS.NAV.CATALOG', icon: 'inventory_2' },
    { id: 'approval', labelKey: 'ADMIN_SETTINGS.NAV.APPROVAL', icon: 'fact_check' },
    { id: 'acquisition', labelKey: 'ADMIN_SETTINGS.NAV.ACQUISITION', icon: 'local_shipping' },
    { id: 'notifications', labelKey: 'ADMIN_SETTINGS.NAV.NOTIFICATIONS', icon: 'notifications' },
    { id: 'display', labelKey: 'ADMIN_SETTINGS.NAV.DISPLAY', icon: 'display_settings' },
    { id: 'sales', labelKey: 'ADMIN_SETTINGS.NAV.SALES', icon: 'point_of_sale' },
  ];

  readonly roundingModes = [
    { value: 'twoDecimals', labelKey: 'ADMIN_SETTINGS.SALES.ROUND_TWO' },
    { value: 'bankers', labelKey: 'ADMIN_SETTINGS.SALES.ROUND_BANKERS' },
  ];

  readonly languages = [
    { value: 'en', labelKey: 'ADMIN_SETTINGS.GENERAL.LANG_EN' },
    { value: 'bs', labelKey: 'ADMIN_SETTINGS.GENERAL.LANG_BS' },
  ];

  readonly timezones = [
    { value: 'Europe/Sarajevo', labelKey: 'ADMIN_SETTINGS.GENERAL.TZ_SARAJEVO' },
    { value: 'UTC', labelKey: 'ADMIN_SETTINGS.GENERAL.TZ_UTC' },
    { value: 'Europe/Berlin', labelKey: 'ADMIN_SETTINGS.GENERAL.TZ_BERLIN' },
  ];

  readonly dateFormats = [
    { value: 'dd.MM.yyyy', labelKey: 'ADMIN_SETTINGS.GENERAL.DATE_DMY' },
    { value: 'yyyy-MM-dd', labelKey: 'ADMIN_SETTINGS.GENERAL.DATE_YMD' },
    { value: 'MM/dd/yyyy', labelKey: 'ADMIN_SETTINGS.GENERAL.DATE_MDY' },
  ];

  readonly generalForm = new FormGroup({
    language: new FormControl<string>(localStorage.getItem('language') || 'en', { nonNullable: true }),
    timezone: new FormControl<string>('Europe/Sarajevo', { nonNullable: true }),
    dateFormat: new FormControl<string>('dd.MM.yyyy', { nonNullable: true }),
  });

  readonly catalogForm = new FormGroup({
    defaultPageSize: new FormControl<number>(10, { nonNullable: true }),
    showDraftInList: new FormControl(true, { nonNullable: true }),
    requireCoverImage: new FormControl(false, { nonNullable: true }),
  });

  readonly approvalForm = new FormGroup({
    requirePublishApproval: new FormControl(true, { nonNullable: true }),
    requireAcquisitionApproval: new FormControl(true, { nonNullable: true }),
    autoApproveBelowBam: new FormControl<number | null>(50),
  });

  readonly acquisitionForm = new FormGroup({
    defaultLeadTimeDays: new FormControl<number>(7, { nonNullable: true }),
    minLicenseBatch: new FormControl<number>(10, { nonNullable: true }),
    allowPartialFulfillment: new FormControl(true, { nonNullable: true }),
  });

  readonly notificationsForm = new FormGroup({
    emailOnPendingApproval: new FormControl(true, { nonNullable: true }),
    emailOnLowLicenses: new FormControl(true, { nonNullable: true }),
    lowLicenseThreshold: new FormControl<number>(5, { nonNullable: true }),
    inAppAlerts: new FormControl(true, { nonNullable: true }),
  });

  readonly displayForm = new FormGroup({
    compactTables: new FormControl(false, { nonNullable: true }),
    showProductThumbnails: new FormControl(true, { nonNullable: true }),
    stickyAdminHeader: new FormControl(true, { nonNullable: true }),
  });

  /**
   * Sales rules from the project brief:
   * base BAM, supported BAM+EUR, currency change only before payment,
   * Stripe payment, refund within 14 days, full refund only,
   * no new refund if an active/successful one already exists.
   */
  readonly salesForm = new FormGroup({
    baseCurrency: new FormControl({ value: 'BAM', disabled: true }, { nonNullable: true }),
    supportBam: new FormControl({ value: true, disabled: true }, { nonNullable: true }),
    supportEur: new FormControl(true, { nonNullable: true }),
    roundingMode: new FormControl<string>('twoDecimals', { nonNullable: true }),
    allowCurrencyChangeBeforePayment: new FormControl(true, { nonNullable: true }),
    stripeCardEnabled: new FormControl(true, { nonNullable: true }),
    refundWindowDays: new FormControl<number>(14, { nonNullable: true }),
    fullRefundOnly: new FormControl({ value: true, disabled: true }, { nonNullable: true }),
    blockDuplicateRefundRequests: new FormControl(true, { nonNullable: true }),
  });

  selectSection(id: SettingsSectionId): void {
    this.activeSection = id;
  }

  saveStub(sectionKey: string): void {
    if (sectionKey === 'general') {
      const lang = this.generalForm.controls.language.value;
      this.translate.addLangs(['en', 'bs']);
      localStorage.setItem('language', lang);
      this.translate.use(lang).subscribe({
        next: () => this.toaster.success(this.translate.instant('ADMIN_SETTINGS.STUB_SAVED')),
        error: () => this.toaster.success(this.translate.instant('ADMIN_SETTINGS.STUB_SAVED')),
      });
      return;
    }

    this.toaster.success(this.translate.instant('ADMIN_SETTINGS.STUB_SAVED'));
  }
}
