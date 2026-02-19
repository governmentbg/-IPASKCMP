import { Component, OnInit } from '@angular/core';
import { NomenclaturesService } from '../../services/nomenclatures/nomenclatures.service';
import { NavController, LoadingController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';

@Component({
    selector: 'app-category',
    templateUrl: './category.page.html',
    styleUrls: ['./category.page.scss'],
})
export class CategoryPage implements OnInit {
    categoreis: any[] = [];

    constructor(private nomenclaturesService: NomenclaturesService,
                private nav: NavController,
                private signalDataService: SignalDataService,
                private loadingController: LoadingController) {
        this.signalDataService.reset();
    }

    async ngOnInit() {
        const loading = await this.loadingController.create();
        loading.present();
        this.nomenclaturesService.getCategoreis().then(categories => {
            loading.dismiss();
            this.categoreis = categories;
        });
    }

    categorySelected(categoryId): void {
        this.signalDataService.categoryId = categoryId;
        this.nav.navigateForward('/signal/script');
    }

}
