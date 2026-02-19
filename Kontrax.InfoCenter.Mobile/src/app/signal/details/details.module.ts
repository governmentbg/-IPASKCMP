import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Routes, RouterModule } from '@angular/router';

import { IonicModule } from '@ionic/angular';

import { DetailsPage } from './details.page';
import { StatusComponent } from '../../status/status.component';
import { ImageViewerComponent } from '../../image-viewer/image-viewer.component';
import { SocialSharing } from '@ionic-native/social-sharing/ngx';

const routes: Routes = [
  {
    path: '',
    component: DetailsPage
  }
];

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    RouterModule.forChild(routes)
    ],
    providers: [SocialSharing],
    entryComponents: [ImageViewerComponent],
    declarations: [DetailsPage, ImageViewerComponent]
})
export class DetailsPageModule {}
