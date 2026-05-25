import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InformesRoutingModule } from './informes-routing.module';
import { InformePrestamosVigentesComponent } from './informe-prestamos-vigentes.component';

@NgModule({
  declarations: [InformePrestamosVigentesComponent],
  imports: [
    CommonModule,
    InformesRoutingModule
  ]
})
export class InformesModule {}
