import { Injectable, inject, signal } from '@angular/core';
import { SwUpdate } from '@angular/service-worker';
interface InstallEvent extends Event {
  prompt(): Promise<void>;
}
@Injectable({ providedIn: 'root' })
export class InstallService {
  readonly update = signal(false);
  readonly available = signal<InstallEvent | null>(null);
  constructor() {
    window.addEventListener('beforeinstallprompt', (e) => {
      e.preventDefault();
      this.available.set(e as InstallEvent);
    });
    inject(SwUpdate, { optional: true })?.versionUpdates.subscribe((e) => {
      if (e.type === 'VERSION_READY') this.update.set(true);
    });
  }
  async install() {
    await this.available()?.prompt();
    this.available.set(null);
  }
  reload() {
    location.reload();
  }
}
