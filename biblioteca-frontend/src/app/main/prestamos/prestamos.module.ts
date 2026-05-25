import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { PrestamosRoutingModule } from './prestamos-routing.module';
import { PrestamosComponent } from './prestamos.component';

@NgModule({
  declarations: [PrestamosComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    PrestamosRoutingModule
  ]
})
export class PrestamosModule {}
