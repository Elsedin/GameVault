import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { catchError, forkJoin, Observable, of, switchMap } from 'rxjs';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { GetMeQueryDto } from '../../../api-services/auth/auth-api.model';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import {
  ListOrdersWithItemsRequest,
  OrderStatusType
} from '../../../api-services/orders/orders-api.models';
import { ProductsApiService } from '../../../api-services/products/products-api.service';
import {
  GetProductByIdQueryDto,
  ListProductReviewsRequest,
  PRODUCT_REVIEW_COMMENT_MAX_LENGTH,
  PRODUCT_REVIEW_MAX_RATING,
  PRODUCT_REVIEW_MIN_RATING,
  ProductRatingSummaryDto,
  ProductReviewDto
} from '../../../api-services/products/products-api.models';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { allItemsPaging } from '../../../core/models/paging/paging-utils';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { CartService } from '../../../core/services/cart/cart.service';
import { ToasterService } from '../../../core/services/toaster.service';

interface ReviewForm {
  rating: FormControl<number | null>;
  comment: FormControl<string>;
}

function requiredTrimmed(control: AbstractControl): ValidationErrors | null {
  const value = typeof control.value === 'string' ? control.value.trim() : '';
  return value.length === 0 ? { required: true } : null;
}

/**
 * Public product details (/products/:id).
 * Anyone can read the average rating, review count, and review list.
 * A signed-in customer who paid for the product can create or update a review.
 * A guest who tries to submit is sent to login and returned here.
 */
@Component({
  selector: 'app-product-details',
  standalone: false,
  templateUrl: './product-details.component.html',
  styleUrl: './product-details.component.scss'
})
export class ProductDetailsComponent extends BaseComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productsApi = inject(ProductsApiService);
  private ordersApi = inject(OrdersApiService);
  private authApi = inject(AuthApiService);
  private destroyRef = inject(DestroyRef);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);
  private cart = inject(CartService);

  protected auth = inject(AuthFacadeService);

  readonly minRating = PRODUCT_REVIEW_MIN_RATING;
  readonly maxRating = PRODUCT_REVIEW_MAX_RATING;
  readonly commentMaxLength = PRODUCT_REVIEW_COMMENT_MAX_LENGTH;
  readonly ratingChoices = [1, 2, 3, 4, 5];

  productId = 0;
  product: GetProductByIdQueryDto | null = null;
  summary: ProductRatingSummaryDto | null = null;
  reviews: ProductReviewDto[] = [];
  myReview: ProductReviewDto | null = null;

  reviewsPage = 1;
  reviewsPageSize = 10;
  reviewsTotal = 0;
  reviewsTotalPages = 0;
  reviewsLoading = false;

  /** null until eligibility is known for a signed-in user */
  canReview: boolean | null = null;
  eligibilityLoading = false;
  isSubmitting = false;

  reviewForm = new FormGroup<ReviewForm>({
    rating: new FormControl<number | null>(null, {
      validators: [Validators.required, Validators.min(this.minRating), Validators.max(this.maxRating)]
    }),
    comment: new FormControl('', {
      nonNullable: true,
      validators: [requiredTrimmed, Validators.maxLength(this.commentMaxLength)]
    })
  });

  ngOnInit(): void {
    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.productId = Number(params.get('id'));
      this.loadPage();
    });
  }

  get outOfStock(): boolean {
    return (this.product?.availableLicenseCount ?? 0) <= 0;
  }

  get averageLabel(): string {
    if (!this.summary || this.summary.reviewCount === 0) {
      return '';
    }
    return this.summary.averageRating.toFixed(1);
  }

  retry(): void {
    this.loadPage();
  }

  addToCart(): void {
    if (!this.product || this.outOfStock) {
      return;
    }

    this.cart.add({
      id: this.product.id,
      name: this.product.name,
      price: this.product.priceBam,
      imageUrl: this.product.coverImagePath
    });
    this.toaster.success(this.translate.instant('CART.ADDED', { name: this.product.name }), 2000);
  }

  starIcon(value: number, rating: number): string {
    return rating >= value ? 'star' : 'star_border';
  }

  setRating(value: number): void {
    if (this.auth.isAuthenticated() && !this.canReview) {
      return;
    }
    this.reviewForm.controls.rating.setValue(value);
    this.reviewForm.controls.rating.markAsTouched();
  }

  goToLogin(): void {
    this.router.navigate(['/auth/login'], {
      queryParams: { returnUrl: `/products/${this.productId}` }
    });
  }

  goToReviewsPage(page: number): void {
    if (page < 1 || (this.reviewsTotalPages && page > this.reviewsTotalPages)) {
      return;
    }
    this.reviewsPage = page;
    this.loadReviews();
  }

  submitReview(): void {
    if (!this.auth.isAuthenticated()) {
      this.goToLogin();
      return;
    }

    if (!this.canReview) {
      return;
    }

    const comment = this.reviewForm.controls.comment.value.trim();
    this.reviewForm.controls.comment.setValue(comment);
    this.reviewForm.markAllAsTouched();

    if (this.reviewForm.invalid) {
      return;
    }

    const rating = this.reviewForm.controls.rating.value;
    if (rating == null) {
      return;
    }

    const wasUpdate = !!this.myReview;
    this.isSubmitting = true;

    this.productsApi
      .upsertReview(this.productId, { rating, comment })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (review) => {
          this.isSubmitting = false;
          this.myReview = review;
          this.toaster.success(
            this.translate.instant(wasUpdate ? 'PRODUCT_DETAILS.UPDATED' : 'PRODUCT_DETAILS.SUBMITTED')
          );
          this.reviewsPage = 1;
          this.loadReviewsAndSummary();
        },
        error: (err: HttpErrorResponse) => {
          this.isSubmitting = false;
          if (err.status === 409) {
            this.canReview = false;
            this.toaster.error(getErrorMessage(err));
            return;
          }
          this.toaster.error(applyServerErrors(this.reviewForm, err));
        }
      });
  }

  private loadPage(): void {
    this.product = null;
    this.summary = null;
    this.reviews = [];
    this.myReview = null;
    this.canReview = null;
    this.reviewsPage = 1;
    this.reviewForm.reset({ rating: null, comment: '' });

    if (!Number.isInteger(this.productId) || this.productId <= 0) {
      this.stopLoading(this.translate.instant('PRODUCT_DETAILS.NOT_FOUND'));
      return;
    }

    this.startLoading();

    this.productsApi
      .getById(this.productId)
      .pipe(
        switchMap((product) =>
          forkJoin({
            product: of(product),
            summary: this.productsApi.getReviewSummary(this.productId),
            reviews: this.productsApi.listReviews(this.productId, this.reviewsRequest())
          })
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: ({ product, summary, reviews }) => {
          this.product = product;
          this.summary = summary;
          this.applyReviewsPage(reviews);
          this.stopLoading();
          this.loadEligibility();
        },
        error: (err: HttpErrorResponse) => {
          const message =
            err.status === 404
              ? this.translate.instant('PRODUCT_DETAILS.NOT_FOUND')
              : getErrorMessage(err);
          this.stopLoading(message);
        }
      });
  }

  private loadReviewsAndSummary(): void {
    forkJoin({
      summary: this.productsApi.getReviewSummary(this.productId),
      reviews: this.productsApi.listReviews(this.productId, this.reviewsRequest())
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ summary, reviews }) => {
          this.summary = summary;
          this.applyReviewsPage(reviews);
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  private loadReviews(): void {
    this.reviewsLoading = true;
    this.productsApi
      .listReviews(this.productId, this.reviewsRequest())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (page) => {
          this.applyReviewsPage(page);
          this.reviewsLoading = false;
          const lastPage = Math.max(1, page.totalPages);
          if (page.items.length === 0 && this.reviewsPage > lastPage) {
            this.goToReviewsPage(lastPage);
          }
        },
        error: (err) => {
          this.reviewsLoading = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  private applyReviewsPage(page: { items: ProductReviewDto[]; totalItems: number; totalPages: number }): void {
    this.reviews = page.items;
    this.reviewsTotal = page.totalItems;
    this.reviewsTotalPages = page.totalPages;
  }

  private reviewsRequest(): ListProductReviewsRequest {
    const request = new ListProductReviewsRequest();
    request.paging.page = this.reviewsPage;
    request.paging.pageSize = this.reviewsPageSize;
    return request;
  }

  private loadEligibility(): void {
    this.myReview = null;
    this.canReview = null;

    if (!this.auth.isAuthenticated()) {
      this.canReview = false;
      return;
    }

    this.eligibilityLoading = true;

    this.productsApi
      .getMyReview(this.productId)
      .pipe(
        catchError((err: HttpErrorResponse) => {
          if (err.status === 404) {
            return of(null);
          }
          throw err;
        }),
        switchMap((mine) =>
          this.loadCanReview$().pipe(
            switchMap((canReview) => of({ mine, canReview }))
          )
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: ({ mine, canReview }) => {
          this.eligibilityLoading = false;
          this.canReview = canReview;
          if (mine) {
            this.myReview = mine;
            this.reviewForm.setValue({ rating: mine.rating, comment: mine.comment });
          }
        },
        error: (err) => {
          this.eligibilityLoading = false;
          this.canReview = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  /** Paid-order check still runs when the customer already has a review, because a later refund blocks edits. */
  private loadCanReview$(): Observable<boolean> {
    const ordersRequest = new ListOrdersWithItemsRequest();
    ordersRequest.paging = { ...allItemsPaging };
    const orders$ = this.ordersApi.listWithItems(ordersRequest);

    if (this.auth.isAdmin()) {
      return forkJoin({
        orders: orders$,
        me: this.authApi.getMe()
      }).pipe(
        switchMap(({ orders, me }) => of(this.hasPaidOrderForProduct(orders.items, me)))
      );
    }

    return orders$.pipe(
      switchMap((orders) => of(this.hasPaidOrderForProduct(orders.items, null)))
    );
  }

  private hasPaidOrderForProduct(
    orders: { status: OrderStatusType; user: { userFirstname: string | null; userLastname: string | null }; items: { product: { productId: number } }[] }[],
    me: GetMeQueryDto | null
  ): boolean {
    return orders.some((order) => {
      if (order.status !== OrderStatusType.Paid) {
        return false;
      }
      if (me && (order.user.userFirstname !== me.firstname || order.user.userLastname !== me.lastname)) {
        return false;
      }
      return order.items.some((item) => item.product.productId === this.productId);
    });
  }
}
