import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Routes, RouterModule } from '@angular/router';

import { IonicModule } from '@ionic/angular';

import { ConfirmAddressPage } from './confirm-address.page';
import { NativeGeocoder } from '@ionic-native/native-geocoder/ngx';

const routes: Routes = [
    {
        path: '',
        component: ConfirmAddressPage
    }
];

@NgModule({
    imports: [
        CommonModule,
        FormsModule,
        IonicModule,
        RouterModule.forChild(routes)
    ],
    declarations: [ConfirmAddressPage],
    providers: [NativeGeocoder]
})
export class ConfirmAddressPageModule {
}
