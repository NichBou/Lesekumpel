import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { UiTestRoutingModule } from './ui-test-routing.module';
import { UiTestComponent } from './ui-test.component';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';


@NgModule({
  declarations: [
    UiTestComponent
  ],
  imports: [
    CommonModule,
    UiTestRoutingModule,
    MatSlideToggleModule
  ]
})
export class UiTestModule { }
