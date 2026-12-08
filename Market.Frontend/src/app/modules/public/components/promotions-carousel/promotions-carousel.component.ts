import { Component, inject, Input } from '@angular/core';
import { Router, UrlTree } from '@angular/router';

/** Legacy promotion slide input (starter carousel; not used by GameVault home). */
export interface PromotionBanner {
  id: number;
  title: string;
  imageUrl: string;
  targetUrl: string | null;
}

interface PromotionSlide {
  id: number;
  title: string;
  imageUrl: string;
  /** app route ("/search?genreId=2") → routerLink */
  internalLink: UrlTree | null;
  /** absolute http(s) URL → opens in a new tab */
  externalLink: string | null;
}

/**
 * Promotions from the home page: one banner at a time, arrows and dots for selection.
 * A promotion's targetUrl is either an app route or an absolute address (the backend validates that).
 */
@Component({
  selector: 'app-promotions-carousel',
  standalone: false,
  templateUrl: './promotions-carousel.component.html',
  styleUrl: './promotions-carousel.component.scss'
})
export class PromotionsCarouselComponent {
  private router = inject(Router);

  slides: PromotionSlide[] = [];
  index = 0;

  @Input({ required: true })
  set promotions(value: PromotionBanner[]) {
    this.slides = value.map((p) => this.toSlide(p));
    this.index = 0;
  }

  get current(): PromotionSlide | undefined {
    return this.slides[this.index];
  }

  previous(): void {
    this.index = (this.index - 1 + this.slides.length) % this.slides.length;
  }

  next(): void {
    this.index = (this.index + 1) % this.slides.length;
  }

  goTo(index: number): void {
    this.index = index;
  }

  private toSlide(p: PromotionBanner): PromotionSlide {
    const target = p.targetUrl?.trim() ?? '';
    const isAppPath = target.startsWith('/') && !target.startsWith('//');
    const isExternal = /^https?:\/\//i.test(target);

    return {
      id: p.id,
      title: p.title,
      imageUrl: p.imageUrl,
      // parseUrl: a routerLink with a string would turn "?" from the address into part of the path
      internalLink: isAppPath ? this.router.parseUrl(target) : null,
      externalLink: isExternal ? target : null
    };
  }
}
