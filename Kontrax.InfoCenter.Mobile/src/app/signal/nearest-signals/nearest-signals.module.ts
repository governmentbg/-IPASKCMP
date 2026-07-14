import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Routes, RouterModule } from '@angular/router';

import { IonicModule } from '@ionic/angular';

import { NearestSignalsPage } from './nearest-signals.page';

const routes: Routes = [
  {
    path: '',
    component: NearestSignalsPage
  }
];

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    RouterModule.forChild(routes)
  ],
  declarations: [NearestSignalsPage]
})
export class NearestSignalsPageModule {}
