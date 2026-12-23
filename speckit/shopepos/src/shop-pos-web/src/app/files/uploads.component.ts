import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { input, output } from '@angular/core';
@Component({
  selector: 'shop-uploads',
  template: ` <label
      >{{ purpose() === 'logo' ? t('شعار مربع', 'Square logo') : t('رفع ملف', 'Upload file') }}
      <input
        type="file"
        [disabled]="busy()"
        (change)="choose($event)"
        [accept]="
          purpose() === 'logo' ? '.png,.jpg,.jpeg,.webp' : '.png,.jpg,.jpeg,.webp,.pdf,.csv,.xlsx'
        "
    /></label>
    @if (busy()) {
      <progress [attr.aria-label]="t('رفع', 'Uploading')"></progress>
    }
    @if (failed()) {
      <button type="button" (click)="upload()">{{ t('إعادة المحاولة', 'Retry') }}</button>
    }
    @if (purpose() === 'logo') {
      <button type="button" (click)="remove()">{{ t('إزالة الشعار', 'Remove logo') }}</button>
    }
    <div role="status">{{ notice() }}</div>`,
})
export class UploadsComponent extends Screen {
  purpose = input<'logo' | 'ticket' | 'general'>('general');
  stored = output<string>();
  failed = signal(false);
  private file?: File;
  choose(event: Event) {
    this.file = (event.target as HTMLInputElement).files?.[0];
    if (this.file) void this.upload();
  }
  remove() {
    return this.run(async () => {
      await this.send('DELETE', 'tenant/logo');
      this.stored.emit('');
      await this.session.load();
    });
  }
  async crop(file: File) {
    if (file.size > 2097152 || !['image/png', 'image/jpeg', 'image/webp'].includes(file.type))
      throw new Error();
    const bitmap = await createImageBitmap(file);
    const size = Math.min(bitmap.width, bitmap.height);
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = Math.min(size, 1024);
    canvas
      .getContext('2d')!
      .drawImage(
        bitmap,
        (bitmap.width - size) / 2,
        (bitmap.height - size) / 2,
        size,
        size,
        0,
        0,
        canvas.width,
        canvas.height,
      );
    bitmap.close();
    return new Promise<File>((resolve, reject) =>
      canvas.toBlob((b) =>
        b ? resolve(new File([b], 'logo.png', { type: 'image/png' })) : reject(),
      ),
    );
  }
  upload() {
    return this.run(async () => {
      this.failed.set(false);
      this.stored.emit('');
      try {
        const payload = new FormData();
        payload.append(
          'file',
          this.purpose() === 'logo' ? await this.crop(this.file!) : this.file!,
        );
        payload.append('purpose', this.purpose());
        const path = { general: 'uploads', logo: 'tenant/logo', ticket: 'support/attachments' }[
          this.purpose()
        ];
        const { id } = await this.send<{ id: string }>('POST', path, payload);
        const user = this.session.profile()?.id;
        for (;;) {
          await new Promise((resolve) => setTimeout(resolve, 2000));
          if (!user || this.session.profile()?.id !== user) return;
          const status = await this.send<{ status: string }>('GET', 'uploads/' + id);
          if (status.status === 'failed') throw new Error();
          if (status.status === 'stored') {
            this.stored.emit(id);
            this.notice.set(this.t('تم الرفع', 'Stored'));
            if (this.purpose() === 'logo') await this.session.load();
            return;
          }
        }
      } catch (e) {
        this.failed.set(true);
        throw e;
      }
    });
  }
}
