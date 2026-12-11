import { Pipe, PipeTransform } from '@angular/core';
import { environment } from '../../../../environments/environment';

/**
 * Relative file path from the backend → full address (environment.apiUrl + path).
 *
 *   @if (product.imageUrl | apiUrl; as src) {
 *     <img [src]="src" [alt]="product.name" />
 *   } @else {
 *     <mat-icon>inventory_2</mat-icon>   <!-- placeholder -->
 *   }
 *
 * The backend returns e.g. "/uploads/products/{guid}.webp", and serves images from its own address
 * (in development https://localhost:7100), not from the Angular app address.
 * An absolute URL (http/https) is returned unchanged; null/empty → null.
 */
@Pipe({
  name: 'apiUrl',
  standalone: false
})
export class ApiUrlPipe implements PipeTransform {
  transform(path: string | null | undefined): string | null {
    if (!path) {
      return null;
    }
    if (/^https?:\/\//i.test(path)) {
      return path;
    }
    const base = environment.apiUrl.replace(/\/+$/, '');
    return `${base}${path.startsWith('/') ? '' : '/'}${path}`;
  }
}
