import { UploadsComponent } from '../files/uploads.component';
import { RouterLink } from '@angular/router';
import { Component, inject } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { MenuComponent } from '../navigation/menu.component';
import { Session } from '../auth/session.service';

@Component({
  imports: [UploadsComponent, RouterLink, TranslatePipe, MenuComponent],
  template: `<section class="card">
    <h2>
      {{ 'welcome' | translate }}، {{ session.profile()?.fullName || session.profile()?.userName }}
    </h2>
    @if (session.denied()) {
      <div role="alert">{{ 'denied' | translate }}</div>
    }
    @if (session.allows('tenants.manage')) {
      <a routerLink="/platform/tenants">{{ 'shops' | translate }}</a>
    }
    @if (session.allows('store_types.manage')) {
      <a routerLink="/platform/store-types">{{ 'types' | translate }}</a>
    }
    @if (session.allows('support.manage')) {
      <a routerLink="/platform/tickets">{{ 'tickets' | translate }}</a>
    }
    <a routerLink="/support">{{ 'help' | translate }}</a>
    @if (session.allows('uploads.manage')) {
      <shop-uploads />
    }
    <nav><shop-menu [items]="session.menu()" /></nav>
  </section>`,
})
export class Home {
  readonly session = inject(Session);
}
