import { Component, DestroyRef, EventEmitter, inject, Input, Output } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap, tap } from 'rxjs';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import { ErrorDto } from '../../../../../core/models/error-dto';
import { getErrorMessage } from '../../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../../shared/models/dialog-config.model';

/** The same rules as on the backend (UploadProductImageCommandValidator). */
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];
const MAX_SIZE_BYTES = 2 * 1024 * 1024;

/**
 * EXAMPLE: IMAGE UPLOAD (multipart/form-data).
 *
 * 1. <input type="file"> → type and size check ON THE CLIENT (a fast message, without sending 5 MB to the server)
 * 2. preview of the selected image before sending (URL.createObjectURL — released afterwards)
 * 3. POST /Products/{id}/image with the "file" field → the server checks again (and the file signature) and returns { imageUrl }
 * 4. DELETE /Products/{id}/image removes the image
 *
 * The image is not sent together with the product form: upload is a separate call, so it works only for
 * an existing product (that is why it is on the edit page, not the add page).
 */
@Component({
  selector: 'app-product-image',
  standalone: false,
  templateUrl: './product-image.component.html',
  styleUrl: './product-image.component.scss'
})
export class ProductImageComponent {
  @Input({ required: true }) productId!: number;
  /** current image from the server (relative path) or null */
  @Input() imageUrl: string | null = null;
  @Output() imageUrlChange = new EventEmitter<string | null>();

  private api = inject(ProductsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);

  readonly accept = ALLOWED_TYPES.join(',');
  readonly maxSizeMb = MAX_SIZE_BYTES / 1024 / 1024;

  selectedFile: File | null = null;
  previewUrl: string | null = null;
  /** validation error on the client or from the server (the "file" field) */
  fileError: string | null = null;
  isBusy = false;

  constructor() {
    // an object URL keeps the file in memory until it is released
    inject(DestroyRef).onDestroy(() => this.clearSelection());
  }

  onFileSelected(input: HTMLInputElement): void {
    const file = input.files?.[0] ?? null;
    // the same file can be selected again (otherwise change would not fire)
    input.value = '';
    this.clearSelection();

    if (!file) {
      return;
    }
    if (!ALLOWED_TYPES.includes(file.type)) {
      this.fileError = this.translate.instant('VALIDATION.FILE_TYPE', { types: 'JPG, PNG, WEBP' });
      return;
    }
    if (file.size > MAX_SIZE_BYTES) {
      this.fileError = this.translate.instant('VALIDATION.FILE_SIZE', { max: this.maxSizeMb });
      return;
    }

    this.selectedFile = file;
    this.previewUrl = URL.createObjectURL(file);
  }

  upload(): void {
    if (!this.selectedFile || this.isBusy) {
      return;
    }

    this.isBusy = true;
    this.api.uploadImage(this.productId, this.selectedFile).subscribe({
      next: ({ imageUrl }) => {
        this.isBusy = false;
        this.clearSelection();
        this.imageUrlChange.emit(imageUrl);
        this.toaster.success(this.translate.instant('PRODUCTS.IMAGE.UPLOADED'));
      },
      error: (err: HttpErrorResponse) => {
        this.isBusy = false;
        // a validation error is on the "file" field; otherwise a general message
        const fileFieldError = (err.error as Partial<ErrorDto> | null)?.errors?.find(
          (e) => e.field?.toLowerCase() === 'file'
        );
        this.fileError = fileFieldError?.message ?? getErrorMessage(err);
      }
    });
  }

  cancelSelection(): void {
    this.clearSelection();
  }

  remove(): void {
    this.dialogHelper
      .confirm('PRODUCTS.IMAGE.DELETE_TITLE', 'PRODUCTS.IMAGE.DELETE_MESSAGE')
      .pipe(
        // "Ne" or a closed dialog → do nothing
        filter((result) => result?.button === DialogButton.YES),
        tap(() => (this.isBusy = true)),
        // one chain instead of subscribe inside subscribe
        switchMap(() => this.api.deleteImage(this.productId))
      )
      .subscribe({
        next: () => {
          this.isBusy = false;
          this.imageUrlChange.emit(null);
          this.toaster.success(this.translate.instant('PRODUCTS.IMAGE.DELETED'));
        },
        error: (err: HttpErrorResponse) => {
          this.isBusy = false;
          this.fileError = getErrorMessage(err);
        }
      });
  }

  private clearSelection(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
    }
    this.previewUrl = null;
    this.selectedFile = null;
    this.fileError = null;
  }
}
