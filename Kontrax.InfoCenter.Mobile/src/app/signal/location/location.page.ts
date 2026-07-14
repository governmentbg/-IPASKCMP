import { Component, OnInit, Inject } from '@angular/core';
import {
    GoogleMap,
    GoogleMaps,
    GoogleMapsAnimation,
    GoogleMapsEvent,
    LatLng,
    Marker,
    Environment,
    MyLocation
} from '@ionic-native/google-maps';
import { Platform, LoadingController, ToastController, AlertController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { NavController } from '@ionic/angular';
import { SignalApiService } from '../../services/signal/signal-api.service';
import { DOCUMENT } from '@angular/common';
import { darkStyle } from './map-dark-style';

@Component({
    selector: 'app-location',
    templateUrl: './location.page.html',
    styleUrls: ['./location.page.scss'],
})
export class LocationPage implements OnInit {
    map: GoogleMap;
    loading: boolean = false;
    showLocationFab: boolean = false;
    disableButton: boolean = false;
    sofiaCenterlatLng = new LatLng(42.698334, 23.319941);

    constructor(@Inject(DOCUMENT) private doc: Document,
        private platform: Platform,
        private signalDataService: SignalDataService,
        private loadingController: LoadingController,
        private nav: NavController,
        private toastController: ToastController,
        private signalApiService: SignalApiService,
        private alertController: AlertController) {
        // Set Sofia center for default
        const latLng = new LatLng(42.698334, 23.319941);
        this.signalDataService.location = latLng;
    }

    async ngOnInit() {
        await this.platform.ready();

        await this.loadMap();
        this.showLocationFab = true;
    }

    async loadMap() {
        // This code is necessary for browser
        Environment.setEnv({
            'API_KEY_FOR_BROWSER_RELEASE': '...',
            'API_KEY_FOR_BROWSER_DEBUG': '...'
        });

        const appEl = this.doc.querySelector('ion-app');
        let isDark = false;
        let style = [];
        if (appEl.classList.contains('dark-theme')) {
            style = darkStyle;
        }

        this.map = GoogleMaps.create('map_canvas_location', { styles: style });
        this.getLocation();
    }

    getLocation(): void {
        this.loading = true;
        this.map.getMyLocation().then((location: MyLocation) => {
            this.signalDataService.location = location.latLng;
            this.loading = false;
            this.setMarkerOnMap(location.latLng);
        }, async err => {
            console.log(err);
            this.loading = false;

            // Set Sofia center for default
            const latLng = new LatLng(42.698334, 23.319941);
            this.signalDataService.location = latLng;
            this.setMarkerOnMap(latLng);
            const toast = await this.toastController.create({
                message: 'Локацията на устройството е изключена',
                position: 'bottom',
                color: 'warning',
                duration: 5000
            });
            toast.present();
        });
    }

    async setMarkerOnMap(location: LatLng) {
        this.map.clear();
        this.map.animateCamera({
            target: location,
            zoom: 17,
            tilt: 30,
            duration: 1000
        });

        let marker: Marker = this.map.addMarkerSync({
            position: location,
            animation: GoogleMapsAnimation.BOUNCE,
            draggable: true
        });

        marker.addEventListener(GoogleMapsEvent.MARKER_DRAG_END).subscribe(e => {
            this.signalDataService.location = marker.getPosition();
        });
    }

    async goToNextSection(): Promise<void> {
        if (this.signalDataService.location.lat == this.sofiaCenterlatLng.lat && this.signalDataService.location.lng == this.sofiaCenterlatLng.lng) {
            const alert = await this.alertController.create({
                header: 'Местоположение',
                message: 'Моля, изберете точното местоположение върху картата',
                buttons: ['OK']
            });

            await alert.present();
            return;
        }
        else {

            this.disableButton = true;
            this.loading = true;
            this.signalApiService.getNearestSignals(this.signalDataService.location)
                .then(nearestSignals => {
                    console.log('Nearest Signals');
                    console.log(nearestSignals);
                    this.loading = false;
                    this.disableButton = false;
                    if (nearestSignals && nearestSignals.length > 0) {
                        this.signalDataService.nearestSignals = nearestSignals;
                        this.nav.navigateForward('/signal/nearest-signals');
                    } else {
                        this.nav.navigateForward('/signal/confirm-address');
                    }
                });
        }
    }

}
