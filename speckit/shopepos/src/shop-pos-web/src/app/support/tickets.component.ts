import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { ActivatedRoute } from '@angular/router';
import { UploadsComponent } from '../files/uploads.component';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
interface Ticket {
  id: string;
  subject: string;
  description: string;
  status: string;
  attachmentId?: string;
  replies: { id: string; body: string }[];
}
interface Help {
  help: string;
  phone?: string;
  whatsapp?: string;
  email?: string;
}
@Component({
  imports: [ReactiveFormsModule, UploadsComponent],
  template: ` <section class="card">
    <h2>{{ t('الدعم الفني', 'Support') }}</h2>
    @if (help(); as info) {
      <p>{{ info.help }}</p>
      @if (info.phone) {
        <a [href]="'tel:' + info.phone">{{ info.phone }}</a>
      }
      @if (info.whatsapp) {
        <a [href]="'https://wa.me/' + info.whatsapp">WhatsApp</a>
      }
      @if (info.email) {
        <a [href]="'mailto:' + info.email">{{ info.email }}</a>
      }
    }
    @if (!platform && session.allows('support.create')) {
      <form [formGroup]="ticket" (ngSubmit)="create()">
        <label>{{ t('الموضوع', 'Subject') }}<input formControlName="subject" required /></label>
        <label
          >{{ t('التفاصيل', 'Description')
          }}<textarea formControlName="description" required></textarea>
        </label>
        <shop-uploads #uploader purpose="ticket" (stored)="attachment = $event" />
        <button [disabled]="busy() || uploader.busy() || ticket.invalid">
          {{ t('إرسال التذكرة', 'Submit ticket') }}
        </button>
      </form>
    }
    @for (row of rows(); track row.id) {
      <button (click)="view(row.id)">{{ row.subject }} · {{ status(row.status) }}</button>
    }
    @if (detail(); as item) {
      <article>
        <h3>{{ item.subject }}</h3>
        <p>{{ item.description }}</p>
        @if (item.attachmentId) {
          <button (click)="download(item)">{{ t('تنزيل المرفق', 'Download attachment') }}</button>
        }
        @for (reply of item.replies; track reply.id) {
          <p>{{ reply.body }}</p>
        }
        @if (platform && item.status !== 'closed') {
          <label>{{ t('الرد', 'Reply') }}<textarea [formControl]="body"></textarea></label>
          <button (click)="answer(item.id, false)" [disabled]="!body.value.trim()">
            {{ t('إرسال', 'Send') }}
          </button>
          <button (click)="answer(item.id, true)">{{ t('إغلاق', 'Close') }}</button>
        }
      </article>
    }
    <div role="alert">{{ notice() }}</div>
  </section>`,
})
export class TicketsComponent extends Screen {
  platform = inject(ActivatedRoute).snapshot.data['platform'] === true;
  http = inject(HttpClient);
  path = this.platform ? 'platform/tickets' : 'support/tickets';
  rows = signal<Ticket[]>([]);
  detail = signal<Ticket | null>(null);
  help = signal<Help | null>(null);
  ticket = new FormGroup({ subject: text(), description: text() });
  body = text();
  attachment = '';
  constructor() {
    super();
    void this.run(async () => {
      this.help.set(await this.send('GET', 'help'));
      if (this.platform || this.session.allows('support.create')) await this.load();
    });
  }
  status(s: string) {
    return s === 'open'
      ? this.t('مفتوحة', 'Open')
      : s === 'answered'
        ? this.t('تم الرد', 'Answered')
        : this.t('مغلقة', 'Closed');
  }
  async load() {
    this.rows.set(await this.list(this.path));
  }
  view(id: string) {
    return this.run(async () => this.detail.set(await this.send('GET', this.path + '/' + id)));
  }
  create() {
    return this.run(async () => {
      await this.send('POST', this.path, {
        ...this.ticket.getRawValue(),
        attachmentId: this.attachment || null,
      });
      this.ticket.reset();
      this.attachment = '';
      await this.load();
    });
  }
  answer(id: string, close: boolean) {
    return this.run(async () => {
      await this.send('POST', this.path + '/' + id + (close ? '/close' : '/replies'), {
        body: this.body.value,
      });
      this.body.reset();
      this.detail.set(await this.send('GET', this.path + '/' + id));
      await this.load();
    });
  }
  download(item: Ticket) {
    return this.run(async () => {
      const path = this.platform
        ? this.path + '/' + item.id + '/attachment'
        : 'uploads/' + item.attachmentId + '/content';
      const blob = await firstValueFrom(this.http.get('/api/v1/' + path, { responseType: 'blob' }));
      const link = document.createElement('a');
      link.href = URL.createObjectURL(blob);
      link.download = 'attachment';
      link.click();
      setTimeout(() => URL.revokeObjectURL(link.href), 10000);
    });
  }
}
