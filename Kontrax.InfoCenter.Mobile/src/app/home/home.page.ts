import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NavController, ToastController, Platform } from '@ionic/angular';
import { SignalApiService } from '../services/signal/signal-api.service';
/*import { FCM } from '@ionic-native/fcm/ngx';*/

@Component({
    selector: 'app-home',
    templateUrl: 'home.page.html',
    styleUrls: ['home.page.scss'],
})
export class HomePage implements OnInit {
    signals = [];
    pushes: any = [];
    fakeSignals = [1, 2, 3, 4, 5];
    take: number = 15;
    skip: number = 0;
    loading: boolean = false;

    constructor(private router: Router,
        private activatedRoute: ActivatedRoute,
        private toastController: ToastController,
        private signalApiService: SignalApiService,
        private nav: NavController,
/*        private fcm: FCM,*/
        private platform: Platform) {

        const sendSuccess = this.activatedRoute.snapshot.params['sendSuccess'];
        if (sendSuccess) {
            this.toastController.create({
                message: 'Успешно подаден сигнал',
                duration: 3000,
                position: 'bottom',
                color: 'success'
            }).then((toast) => {
                toast.present();
            });
        }
    }

    ngOnInit(): void {
        this.loading = true;

        this.signalApiService.getSignals(this.take, this.skip).then(res => {
            this.signals = res;
            this.skip += this.take;
            this.take += this.take;
            this.loading = false;
        }).catch(err => {
            alert(err);
            this.loading = false;
        });
    }

    loadSignals(infiniteScroll): void {
        this.signalApiService.getSignals(this.take, this.skip).then(res => {
            for (let i = 0; i < res.length; i++) {
                this.signals.push(res[i]);
            }
            this.skip += this.take;
            this.take += this.take;
            infiniteScroll.target.complete();
        }).catch(err => {
            alert(err);
        });
    }

    goToSignal(): void {
        this.router.navigate(['/signal/category']);
    }

    goToDetails(id): void {
        this.nav.navigateForward(`/signal/details/${id}`);
    }

}
