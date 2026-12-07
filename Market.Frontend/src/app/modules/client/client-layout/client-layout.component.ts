import { Component } from '@angular/core';

/**
 * Layout of the client area (/client/...): the same header as the public area + the page.
 * Add new customer pages as children in client-routing-module.ts.
 */
@Component({
  selector: 'app-client-layout',
  standalone: false,
  templateUrl: './client-layout.component.html',
  styleUrl: './client-layout.component.scss'
})
export class ClientLayoutComponent {}
