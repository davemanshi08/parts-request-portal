import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Store } from '@ngrx/store';
import { PartsRequestsActions } from '../../store/parts-requests.actions';

/** 17 characters, no I, O or Q (ISO 3779). */
export const VIN_PATTERN = /^[A-HJ-NPR-Z0-9]{17}$/i;

@Component({
  selector: 'app-request-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './request-form.component.html',
  styleUrl: './request-form.component.scss',
})
export class RequestFormComponent {
  private readonly store = inject(Store);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.nonNullable.group({
    partNumber: ['', [Validators.required, Validators.maxLength(40)]],
    description: ['', [Validators.required, Validators.maxLength(200)]],
    quantity: [1, [Validators.required, Validators.min(1), Validators.max(999)]],
    vin: ['', [Validators.required, Validators.pattern(VIN_PATTERN)]],
    requestedBy: ['', [Validators.required, Validators.maxLength(80)]],
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    this.store.dispatch(PartsRequestsActions.create({ request: { ...value, vin: value.vin.toUpperCase() } }));
    this.form.reset();
  }
}
