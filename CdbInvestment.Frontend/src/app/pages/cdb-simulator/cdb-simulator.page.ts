import { CommonModule, CurrencyPipe, PercentPipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CalculateCdbResponse } from '../../models/cdb';
import { CdbService } from '../../services/cdb.service';

@Component({
  selector: 'app-cdb-simulator-page',
  imports: [CommonModule, ReactiveFormsModule, CurrencyPipe, PercentPipe],
  templateUrl: './cdb-simulator.page.html',
  styleUrl: './cdb-simulator.page.css'
})
export class CdbSimulatorPageComponent {
  protected isLoading = false;
  protected errorMessage: string | null = null;
  protected result: CalculateCdbResponse | null = null;
  protected readonly form: FormGroup<{
    initialValue: FormControl<number>;
    months: FormControl<number>;
  }>;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly cdbService: CdbService
  ) {
    this.form = this.formBuilder.nonNullable.group({
      initialValue: [1000, [Validators.required, Validators.min(0.01)]],
      months: [12, [Validators.required, Validators.min(2)]]
    });
  }

  protected calculate(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { initialValue, months } = this.form.getRawValue();
    this.errorMessage = null;
    this.result = null;
    this.isLoading = true;

    this.cdbService
      .calculate(initialValue, months)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (response) => {
          this.result = response;
        },
        error: () => {
          this.errorMessage = 'Nao foi possivel calcular o investimento.';
        }
      });
  }
}
