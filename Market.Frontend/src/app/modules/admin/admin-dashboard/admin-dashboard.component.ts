import {
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  inject
} from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Chart, ChartConfiguration, registerables } from 'chart.js';
import { Subscription } from 'rxjs';
import { AcquisitionRequestStatus } from '../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { GetCatalogDashboardStatsQueryDto } from '../../../api-services/dashboard/dashboard-api.models';
import { DashboardApiService } from '../../../api-services/dashboard/dashboard-api.service';
import { ProductStatus } from '../../../api-services/products/products-api.models';

Chart.register(...registerables);

export interface DashboardCard {
  titleKey: string;
  descriptionKey: string;
  icon: string;
  /** Existing admin route, or null for a coming-soon stub */
  link: string | null;
}

const ACQUISITION_STATUSES: AcquisitionRequestStatus[] = [
  AcquisitionRequestStatus.Draft,
  AcquisitionRequestStatus.Pending,
  AcquisitionRequestStatus.Approved,
  AcquisitionRequestStatus.Rejected,
  AcquisitionRequestStatus.ReturnedForEdit,
  AcquisitionRequestStatus.Completed
];

const PRODUCT_STATUSES: ProductStatus[] = [
  ProductStatus.Draft,
  ProductStatus.PendingApproval,
  ProductStatus.Published,
  ProductStatus.Suspended,
  ProductStatus.Withdrawn
];

const ACQUISITION_STATUS_LABEL_KEYS: Record<AcquisitionRequestStatus, string> = {
  [AcquisitionRequestStatus.Draft]: 'ACQUISITION_REQUESTS.STATUS.DRAFT',
  [AcquisitionRequestStatus.Pending]: 'ACQUISITION_REQUESTS.STATUS.PENDING',
  [AcquisitionRequestStatus.Approved]: 'ACQUISITION_REQUESTS.STATUS.APPROVED',
  [AcquisitionRequestStatus.Rejected]: 'ACQUISITION_REQUESTS.STATUS.REJECTED',
  [AcquisitionRequestStatus.ReturnedForEdit]: 'ACQUISITION_REQUESTS.STATUS.RETURNED_FOR_EDIT',
  [AcquisitionRequestStatus.Completed]: 'ACQUISITION_REQUESTS.STATUS.COMPLETED'
};

const PRODUCT_STATUS_LABEL_KEYS: Record<ProductStatus, string> = {
  [ProductStatus.Draft]: 'PRODUCTS.STATUS.DRAFT',
  [ProductStatus.PendingApproval]: 'PRODUCTS.STATUS.PENDING_APPROVAL',
  [ProductStatus.Published]: 'PRODUCTS.STATUS.PUBLISHED',
  [ProductStatus.Suspended]: 'PRODUCTS.STATUS.SUSPENDED',
  [ProductStatus.Withdrawn]: 'PRODUCTS.STATUS.WITHDRAWN'
};

const ACQUISITION_COLORS = ['#9aa3b5', '#f0b429', '#3dd68c', '#ff6b6b', '#7b3fe4', '#4ea1ff'];
const PRODUCT_COLORS = ['#9aa3b5', '#f0b429', '#3dd68c', '#ff6b6b', '#7b3fe4'];

@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss',
})
export class AdminDashboardComponent implements OnInit, OnDestroy {
  private api = inject(DashboardApiService);
  private translate = inject(TranslateService);

  @ViewChild('acquisitionChart') acquisitionChartRef?: ElementRef<HTMLCanvasElement>;
  @ViewChild('productChart') productChartRef?: ElementRef<HTMLCanvasElement>;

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

  isLoading = true;
  errorMessage: string | null = null;
  stats: GetCatalogDashboardStatsQueryDto | null = null;

  private acquisitionChart?: Chart;
  private productChart?: Chart;
  private langSub?: Subscription;
  private renderTimer: ReturnType<typeof setTimeout> | null = null;

  ngOnInit(): void {
    this.langSub = this.translate.onLangChange.subscribe(() => this.scheduleRender());
    this.loadStats();
  }

  ngOnDestroy(): void {
    this.langSub?.unsubscribe();
    if (this.renderTimer) {
      clearTimeout(this.renderTimer);
    }
    this.destroyCharts();
  }

  private loadStats(): void {
    this.isLoading = true;
    this.errorMessage = null;
    this.destroyCharts();

    this.api.catalogStats().subscribe({
      next: (stats) => {
        this.stats = stats;
        this.isLoading = false;
        this.scheduleRender();
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = this.translate.instant('ADMIN_DASHBOARD.LOAD_ERROR');
        console.error('Load catalog dashboard stats error:', err);
      }
    });
  }

  private scheduleRender(): void {
    if (this.renderTimer) {
      clearTimeout(this.renderTimer);
    }

    this.renderTimer = setTimeout(() => this.renderCharts(), 0);
  }

  private renderCharts(): void {
    this.destroyCharts();

    if (!this.stats || !this.acquisitionChartRef || !this.productChartRef) {
      return;
    }

    this.acquisitionChart = new Chart(
      this.acquisitionChartRef.nativeElement,
      this.buildBarChart(
        ACQUISITION_STATUSES.map((status) =>
          this.translate.instant(ACQUISITION_STATUS_LABEL_KEYS[status])
        ),
        ACQUISITION_STATUSES.map((status) =>
          this.countFor(this.stats!.acquisitionRequestsByStatus, status)
        ),
        ACQUISITION_COLORS
      )
    );

    this.productChart = new Chart(
      this.productChartRef.nativeElement,
      this.buildBarChart(
        PRODUCT_STATUSES.map((status) =>
          this.translate.instant(PRODUCT_STATUS_LABEL_KEYS[status])
        ),
        PRODUCT_STATUSES.map((status) =>
          this.countFor(this.stats!.productsByStatus, status)
        ),
        PRODUCT_COLORS
      )
    );
  }

  private countFor<TStatus extends number>(
    rows: { status: TStatus; count: number }[],
    status: TStatus
  ): number {
    return rows.find((row) => row.status === status)?.count ?? 0;
  }

  private buildBarChart(
    labels: string[],
    counts: number[],
    colors: string[]
  ): ChartConfiguration<'bar'> {
    const countLabel = this.translate.instant('ADMIN_DASHBOARD.CHARTS.COUNT');

    return {
      type: 'bar',
      data: {
        labels,
        datasets: [
          {
            label: countLabel,
            data: counts,
            backgroundColor: colors,
            borderRadius: 8,
            maxBarThickness: 48
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: (context) => `${countLabel}: ${context.parsed.y ?? 0}`
            }
          }
        },
        scales: {
          x: {
            ticks: { color: '#9aa3b5' },
            grid: { color: 'rgba(255, 255, 255, 0.08)' }
          },
          y: {
            beginAtZero: true,
            ticks: {
              color: '#9aa3b5',
              precision: 0
            },
            grid: { color: 'rgba(255, 255, 255, 0.08)' }
          }
        }
      }
    };
  }

  private destroyCharts(): void {
    this.acquisitionChart?.destroy();
    this.productChart?.destroy();
    this.acquisitionChart = undefined;
    this.productChart = undefined;
  }
}
