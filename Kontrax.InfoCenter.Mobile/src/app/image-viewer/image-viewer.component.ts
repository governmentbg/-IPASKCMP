import { Component, OnInit } from '@angular/core';
import { ModalController} from "@ionic/angular";
import { Input } from "@angular/core";


@Component({
  selector: 'app-image-viewer',
  templateUrl: './image-viewer.component.html',
  styleUrls: ['./image-viewer.component.scss']
})
export class ImageViewerComponent implements OnInit {
    
    @Input() url: any;
    @Input() downloadurl: any;
    @Input() name: any;

    constructor(public modalController: ModalController) { }

    ngOnInit() {
     
    }

    dismiss() {
        this.modalController.dismiss();
    }
}
