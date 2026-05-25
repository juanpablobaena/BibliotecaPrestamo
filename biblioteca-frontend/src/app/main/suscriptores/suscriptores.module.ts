import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { SuscriptoresRoutingModule } from './suscriptores-routing.module';
import { SuscriptoresComponent } from './suscriptores.component';

@NgModule({
  declarations: [SuscriptoresComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    SuscriptoresRoutingModule
  ]
})
export class SuscriptoresModule {}
