import { Component, OnInit } from '@angular/core';
import { SignalApiService } from '../../services/signal/signal-api.service';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { LoadingController, NavController } from '@ionic/angular';
import { NavigationExtras } from '@angular/router';

@Component({
    selector: 'app-send',
    templateUrl: './send.page.html',
    styleUrls: ['./send.page.scss'],
})
export class SendPage implements OnInit {
    isNotificationAllowed: boolean = false;

    constructor(private signalApiService: SignalApiService,
                private signalDataService: SignalDataService,
                private loadingController: LoadingController,
                private nav: NavController) {
        this.signalDataService.isNotificationAllowed = this.isNotificationAllowed;
    }

    ngOnInit() {
    }

    checkboxChanged(): void {
        this.signalDataService.isNotificationAllowed = this.isNotificationAllowed;
    }

    async send() {
        const loading = await this.loadingController.create();
        loading.present();

        this.signalApiService.send().then(success => {
            if (success) {
                loading.dismiss();
                const navigationExtras: NavigationExtras = {
                    queryParams: { 'sendSuccess': true }
                };
                this.nav.navigateRoot('home/true', navigationExtras);
            } else {
                // TODO:
                loading.dismiss();
                alert('Error');
            }
        });
    }

}
