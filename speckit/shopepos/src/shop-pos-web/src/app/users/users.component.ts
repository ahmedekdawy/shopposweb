import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
interface User {
  id: string;
  fullName: string | null;
  userName: string;
  isActive: boolean;
}
@Component({
  imports: [ReactiveFormsModule],
  template: ` <section class="card">
    <h2>{{ t('المستخدمون', 'Users') }}</h2>
    @for (u of users(); track u.id) {
      <button (click)="edit(u)">
        @if (u.fullName) {
          {{ u.fullName }} ·
        }
        {{ u.userName }}
      </button>
    }
    @if (session.allows('users.manage')) {
      <button (click)="clear()">{{ t('مستخدم جديد', 'New user') }}</button>
      <form [formGroup]="form" (ngSubmit)="save()">
        <label
          >{{ t('الاسم', 'Name') }}<input formControlName="fullName" [required]="!id()"
        /></label>
        <label
          >{{ t('اسم المستخدم', 'Username') }}<input formControlName="userName" required
        /></label>
        @if (!id()) {
          <label
            >{{ t('كلمة المرور', 'Password')
            }}<input
              type="password"
              formControlName="password"
              required
              minlength="8"
              autocomplete="new-password"
          /></label>
        }
        <label
          >{{ t('الأدوار', 'Roles')
          }}<select multiple formControlName="roleIds">
            @for (r of roles(); track r.id) {
              <option [value]="r.id">{{ label(r) }}</option>
            }
          </select></label
        >
        <label class="inline"
          ><input type="checkbox" formControlName="isActive" />{{ t('نشط', 'Active') }}</label
        >
        <button [disabled]="busy() || form.invalid">{{ t('حفظ', 'Save') }}</button>
      </form>
      @if (id()) {
        <button (click)="reset()">{{ t('إعادة تعيين كلمة المرور', 'Reset password') }}</button>
        @if (temporary()) {
          <output dir="ltr">{{ temporary() }}</output><button (click)="temporary.set('')">
            {{ t('إخفاء', 'Dismiss') }}
          </button>
        }
        <button (click)="retire()">{{ t('إيقاف وحذف الأدوار', 'Retire account') }}</button>
      }
    }
    <div role="alert">{{ notice() }}</div>
  </section>`,
})
export class UsersComponent extends Screen {
  users = signal<User[]>([]);
  roles = signal<Named[]>([]);
  id = signal('');
  temporary = signal('');
  form = new FormGroup({
    fullName: text(),
    userName: text(),
    password: text(),
    isActive: new FormControl(true, { nonNullable: true }),
    roleIds: new FormControl<string[]>([], { nonNullable: true }),
  });
  constructor() {
    super();
    void this.run(async () => {
      await this.load();
      if (this.users().length) await this.open(this.users()[0], false);
    });
  }
  async load() {
    this.users.set(await this.list('users'));
  }
  clear() {
    this.id.set('');
    this.form.reset();
    this.temporary.set('');
  }
  async open(u: User, select = true) {
    const item = await this.send<{ user: User; roleIds: string[]; roles: Named[] }>(
      'GET',
      'users/' + u.id,
    );
    this.roles.set(item.roles);
    if (select) {
      this.clear();
      this.id.set(u.id);
      this.form.patchValue({
        ...item.user,
        fullName: item.user.fullName ?? '',
        roleIds: item.roleIds,
      });
    }
  }
  edit(u: User) {
    return this.run(() => this.open(u));
  }
  save() {
    return this.run(async () => {
      await this.send(
        this.id() ? 'PATCH' : 'POST',
        this.id() ? 'users/' + this.id() : 'users',
        this.form.getRawValue(),
      );
      this.clear();
      await this.load();
      await this.session.load();
    });
  }
  reset() {
    return this.run(async () =>
      this.temporary.set(
        (
          await this.send<{ temporaryPassword: string }>(
            'POST',
            'users/' + this.id() + '/reset-password',
          )
        ).temporaryPassword,
      ),
    );
  }
  retire() {
    return this.run(async () => {
      await this.send('DELETE', 'users/' + this.id());
      this.clear();
      await this.load();
    });
  }
}
