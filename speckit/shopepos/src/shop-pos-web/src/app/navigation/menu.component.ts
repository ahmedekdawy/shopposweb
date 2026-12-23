import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { MenuItem } from '../auth/session.service';

@Component({
  selector: 'shop-menu',
  imports: [RouterLink, MenuComponent],
  template: ` <ul>
    @for (item of items(); track item.route) {
      <li>
        @if (item.children.length) {
          <strong>{{ i18n.currentLang() === 'ar' ? item.titleAr : item.titleEn }}</strong>
          <shop-menu [items]="item.children" />
        } @else {
          <a [routerLink]="item.route">{{
            i18n.currentLang() === 'ar' ? item.titleAr : item.titleEn
          }}</a>
        }
      </li>
    }
  </ul>`,
  styles: 'ul{display:flex;gap:1rem;flex-wrap:wrap;list-style:none;padding:0} a{color:#14544c}',
})
export class MenuComponent {
  readonly items = input.required<MenuItem[]>();
  readonly i18n = inject(TranslateService);
}
