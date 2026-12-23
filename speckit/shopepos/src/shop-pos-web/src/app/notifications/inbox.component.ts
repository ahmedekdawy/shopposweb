import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { SwPush } from '@angular/service-worker';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
interface Item {
  id: string;
  title: string;
  body: string;
  isRead: boolean;
  link: string;
}
interface Channel {
  type: string;
  inApp: boolean;
  push: boolean;
}
@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: ` <section class="card">
    <h2>{{ t('الإشعارات', 'Notifications') }}</h2>
    @for (item of items(); track item.id) {
      <article>
        <a [routerLink]="item.link">{{ item.title }}</a>
        <p>{{ item.body }}</p>
        @if (!item.isRead) {
          <button (click)="read(item)">{{ t('تحديد كمقروء', 'Mark read') }}</button>
        }
      </article>
    } @empty {
      <p>{{ t('لا توجد إشعارات', 'No notifications') }}</p>
    }
    @for (p of prefs; track p.type) {
      <fieldset>
        <legend>{{ p.type === 'test' ? t('اختبار', 'Test') : t('الدعم', 'Support') }}</legend>
        <label class="inline"
          ><input type="checkbox" [formControl]="p.inApp" />{{ t('داخل التطبيق', 'In app') }}</label
        >
        <label class="inline"
          ><input type="checkbox" [formControl]="p.push" />{{ t('إشعارات الجهاز', 'Push') }}</label
        >
        <button (click)="save(p.type, p.inApp.value, p.push.value)">{{ t('حفظ', 'Save') }}</button>
      </fieldset>
    }
    @if (push.isEnabled && session.profile()?.vapidPublicKey) {
      <button (click)="subscribe()">{{ t('تفعيل هذا الجهاز', 'Enable this device') }}</button>
      <button (click)="remove()">{{ t('إزالة الجهاز', 'Remove device') }}</button>
    }
    @if (session.allows('notifications.manage')) {
      <button (click)="test()">{{ t('إرسال اختبار', 'Send test') }}</button>
    }
    <div role="status">{{ notice() }}</div>
  </section>`,
})
export class InboxComponent extends Screen {
  push = inject(SwPush);
  items = signal<Item[]>([]);
  prefs = ['test', 'support'].map((type) => ({
    type,
    inApp: new FormControl(true, { nonNullable: true }),
    push: new FormControl(false, { nonNullable: true }),
  }));
  constructor() {
    super();
    void this.run(async () => {
      await this.load();
      for (const p of await this.list<Channel>('me/notification-preferences')) {
        const row = this.prefs.find((x) => x.type === p.type);
        row?.inApp.setValue(p.inApp);
        row?.push.setValue(p.push);
      }
      if (this.push.isEnabled) {
        const existing = await firstValueFrom(this.push.subscription);
        if (existing && localStorage.getItem('deviceId')) await this.bind(existing);
      }
    });
  }
  async load() {
    this.items.set(await this.list('me/notifications'));
  }
  read(item: Item) {
    return this.run(async () => {
      await this.send('PATCH', 'me/notifications/' + item.id, { isRead: true });
      await this.load();
    });
  }
  save(type: string, inApp: boolean, push: boolean) {
    return this.run(() => this.send('PUT', 'me/notification-preferences', { type, inApp, push }));
  }
  test() {
    return this.run(async () => {
      await this.send('POST', 'notifications/test');
      await this.load();
    });
  }
  async bind(s: PushSubscription) {
    const id = localStorage.getItem('deviceId') ?? crypto.randomUUID();
    await this.send('PUT', 'me/push-subscriptions/' + id, {
      endpoint: s.endpoint,
      ...s.toJSON().keys,
    });
    localStorage.setItem('deviceId', id);
  }
  subscribe() {
    return this.run(async () =>
      this.bind(
        await this.push.requestSubscription({
          serverPublicKey: this.session.profile()!.vapidPublicKey!,
        }),
      ),
    );
  }
  remove() {
    return this.run(async () => {
      const id = localStorage.getItem('deviceId');
      if (id) await this.send('DELETE', 'me/push-subscriptions/' + id);
      localStorage.removeItem('deviceId');
      await this.push.unsubscribe();
    });
  }
}
