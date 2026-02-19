import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Routes, RouterModule } from '@angular/router';
import { Camera } from '@ionic-native/camera/ngx';

import { IonicModule } from '@ionic/angular';

import { AttachedDocumentsPage } from './attached-documents.page';
import { FileChooser } from '@ionic-native/file-chooser/ngx';
import { DocumentPicker } from '@ionic-native/document-picker/ngx';

const routes: Routes = [
    {
        path: '',
        component: AttachedDocumentsPage
    }
];

@NgModule({
    imports: [
        CommonModule,
        FormsModule,
        IonicModule,
        RouterModule.forChild(routes)
    ],
    declarations: [AttachedDocumentsPage],
    providers: [
        Camera,
        FileChooser,
        DocumentPicker
    ]
})
export class AttachedDocumentsPageModule {
}
