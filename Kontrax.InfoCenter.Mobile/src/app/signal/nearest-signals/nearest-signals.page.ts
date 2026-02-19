import { Component, OnInit } from '@angular/core';
import { NavController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';

@Component({
    selector: 'app-nearest-signals',
    templateUrl: './nearest-signals.page.html',
    styleUrls: ['./nearest-signals.page.scss'],
})
export class NearestSignalsPage implements OnInit {
    nearestSignals: any[] = [];
    nearestSignalId: any;

    constructor(private nav: NavController,
                public signalDataService: SignalDataService) {
    }

    ngOnInit() {
        this.nearestSignals = this.signalDataService.nearestSignals;
    }

    radioChanged(event) {
        this.signalDataService.nearestSignalId = event.target.value;
    }

    clearNearestSignal() {
        this.signalDataService.nearestSignalId = null;
        this.nearestSignalId = null;
    }

    goForward(): void {
        this.nav.navigateForward('/signal/confirm-address');
    }

    openSignal(id: number) {
        this.nav.navigateForward('/signal/details/' + id);
    }
}