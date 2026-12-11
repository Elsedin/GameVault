import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { MyProfileComponent } from './my-profile/my-profile.component';

/**
 * Account pages shared by admin and customer: "Moj profil" (/admin/profile and /client/profile).
 *
 * Why a small module rather than SharedModule: SharedModule is also imported by AppModule, so
 * everything in it goes into the initial bundle — that is why only small pieces live there
 * (pipe, field error, header). The profile page is needed only by the admin and client areas:
 * AdminModule and ClientModule import this module, and the build extracts it into a shared
 * lazy chunk that loads only when it is needed.
 *
 * The module has no routes of its own: each area declares the route in its own routing module.
 */
@NgModule({
  declarations: [MyProfileComponent],
  imports: [SharedModule],
  exports: [MyProfileComponent]
})
export class AccountModule {}
