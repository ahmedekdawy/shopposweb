import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
interface Permission extends Named {
  code: string;
}
interface Role extends Named {
  systemKey: string;
  grants: { code: string; scope: string; limitValue: number | null }[];
}
@Component({
  imports: [ReactiveFormsModule],
  template: ` <section class="card">
    <h2>{{ t('الأدوار والصلاحيات', 'Roles and permissions') }}</h2>
    <select [formControl]="selection" (change)="select()" [attr.aria-label]="t('الدور', 'Role')">
      <option value="">{{ t('دور جديد', 'New role') }}</option>
      @for (r of roles(); track r.id) {
        <option [value]="r.id">{{ label(r) }}</option>
      }
    </select>
    <label>{{ t('بالعربية', 'Arabic name') }}<input [formControl]="ar" /></label>
    <label>{{ t('بالإنجليزية', 'English name') }}<input [formControl]="en" /></label>
    @if (session.allows('roles.manage') && !protectedRole()) {
      <button (click)="save(false)">{{ t('حفظ الدور', 'Save role') }}</button>
    }
    @if (selection.value) {
      @for (row of rows(); track row.p.id) {
        <div>
          <label class="inline"
            ><input type="checkbox" [formControl]="row.enabled" />{{ label(row.p) }}</label
          >
          @if (row.enabled.value) {
            <label
              >{{ t('النطاق', 'Scope')
              }}<select [formControl]="row.scope">
                <option value="own">{{ t('خاص', 'Own') }}</option>
                <option value="all">{{ t('الكل', 'All') }}</option>
              </select></label
            >
            @if (row.p.code === 'sales.discount') {
              <label
                >{{ t('نسبة الخصم', 'Discount %')
                }}<input type="number" min="0" max="100" [formControl]="row.limit"
              /></label>
              <label class="inline"
                ><input type="checkbox" [formControl]="row.unlimited" />{{
                  t('بلا حد', 'Uncapped')
                }}</label
              >
            }
          }
        </div>
      }
      @if (session.allows('permissions.assign') && !protectedRole()) {
        <button (click)="save(true)">{{ t('حفظ الصلاحيات', 'Save grants') }}</button>
      }
    }
    <div role="alert">{{ notice() }}</div>
  </section>`,
})
export class RolesComponent extends Screen {
  roles = signal<Role[]>([]);
  permissions: Permission[] = [];
  selection = text();
  ar = text();
  en = text();
  protectedRole = signal(false);
  rows = signal<ReturnType<RolesComponent['row']>[]>([]);
  constructor() {
    super();
    void this.run(async () => {
      this.permissions = await this.list('permissions');
      await this.reload();
    });
  }
  async reload() {
    this.roles.set(await this.list('roles'));
    this.select();
  }
  row(p: Permission, role?: Role) {
    const g = role?.grants.find((x) => x.code === p.code);
    return {
      p,
      enabled: new FormControl(!!g),
      scope: text(g?.scope ?? 'all'),
      limit: new FormControl<number | null>(g?.limitValue ?? null),
      unlimited: new FormControl(g?.limitValue === null),
    };
  }
  select() {
    const role = this.roles().find((x) => x.id === this.selection.value);
    this.protectedRole.set(role?.systemKey === 'Admin');
    this.ar.setValue(role?.nameAr ?? '');
    this.en.setValue(role?.nameEn ?? '');
    this.rows.set(this.permissions.map((p) => this.row(p, role)));
  }
  save(assign: boolean) {
    return this.run(async () => {
      const path = 'roles/' + this.selection.value;
      if (assign) {
        const grants = this.rows()
          .filter((x) => x.enabled.value)
          .map((x) => {
            const uncapped = x.p.code === 'sales.discount' && x.unlimited.value;
            return {
              code: x.p.code,
              scope: x.scope.value,
              limitValue: uncapped ? null : x.limit.value,
              uncapped,
            };
          });
        await this.send('PUT', path + '/grants', { grants });
        await this.session.load();
      } else {
        const names = { nameAr: this.ar.value, nameEn: this.en.value };
        if (this.selection.value) await this.send('PATCH', path, names);
        else this.selection.setValue((await this.send<{ id: string }>('POST', 'roles', names)).id);
      }
      await this.reload();
    });
  }
}
