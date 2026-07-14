import { Component, OnInit, Inject, NgZone } from '@angular/core';
import { NavController } from '@ionic/angular';
import {
    GoogleMap,
    GoogleMaps,
    GoogleMapsEvent,
    LatLng,
    Marker,
    MarkerCluster,
    Environment,
    HtmlInfoWindow,
    MyLocation
} from '@ionic-native/google-maps';
import { Platform, LoadingController, ToastController, AlertController } from '@ionic/angular';
import { SignalApiService } from '../../services/signal/signal-api.service';
import { DOCUMENT } from '@angular/common';
import { darkStyle } from './map-dark-style';
import { format, parseISO } from 'date-fns'

@Component({
    selector: 'app-map',
    templateUrl: './map.page.html',
    styleUrls: ['./map.page.scss'],
})
export class MapPage implements OnInit {
    signals = [];
    mapSignals = [];
    map: GoogleMap;
    loading: boolean = false;
    showLocationFab: boolean = false;
    sofiaCenterlatLng = new LatLng(42.698334, 23.319941);
    htmlInfoWindow = new HtmlInfoWindow();

    constructor(@Inject(DOCUMENT) private doc: Document,
        private platform: Platform,
        private loadingController: LoadingController,
        private toastController: ToastController,
        private signalApiService: SignalApiService,
        private alertController: AlertController,
        public ngZone: NgZone,
        private nav: NavController    ) {

        (<any>window).ionicPageRef = {
            zone: this.ngZone,
            component: this
        };
    }

    async ngOnInit() {
        await this.platform.ready();

        await this.loadMap();
        this.signalApiService.getAllSignals().then(res => {
            this.signals = res;
            this.signals.forEach((signal) => {
                this.mapSignals.push({
                    position: { lat: signal.location.lat, lng: signal.location.lng },
                    shortDescription: signal.shortDescription,
                    category: signal.category,
                    status: signal.statusName,
                    timestamp: format(parseISO(signal.timestamp), 'dd/MM/yyyy'),
                    id: signal.id
                });
            });
            this.addCluster(this.mapSignals);
            this.loading = false;
        }).catch(err => {
            alert(err);
            this.loading = false;
        });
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

        this.map = GoogleMaps.create('map_canvas', {
            'camera': {
                'target': {
                    "lat": 42.698334,
                    "lng": 23.319941
                },
                'zoom': 10
            },
            styles: style
        });
        this.getLocation();
    }

    getLocation(): void {
        this.loading = true;
        this.map.getMyLocation().then((location: MyLocation) => {
            this.loading = false;
            this.map.animateCamera({
                target: location.latLng,
                zoom: 17,
                tilt: 30,
                duration: 1000
            });
        }, async err => {
            console.log(err);
            this.loading = false;

            const toast = await this.toastController.create({
                message: 'Локацията на устройството е изключена',
                position: 'bottom',
                color: 'warning',
                duration: 5000
            });
            toast.present();
        });
    }

    addCluster(data) {
        const markerCluster: MarkerCluster = this.map.addMarkerClusterSync({
            markers: data,
            icons: [
                {
                    min: 3,
                    max: 9,
                    url: "./assets/markercluster/m1.png",
                    label: {
                        color: "white"
                    }
                },
                {
                    min: 10,
                    max: 49,
                    url: "./assets/markercluster/m2.png",
                    label: {
                        color: "white"
                    }
                },
                {
                    min: 50,
                    max: 249,
                    url: "./assets/markercluster/m3.png",
                    label: {
                        color: "white"
                    }
                },
                {
                    min: 250,
                    url: "./assets/markercluster/m4.png",
                    label: {
                        color: "white"
                    }
                }
            ]
        });

        markerCluster.on(GoogleMapsEvent.MARKER_CLICK).subscribe((params) => {
            const marker: Marker = params[1];

            //marker.setTitle(marker.get("shortDescription"));
            //marker.showInfoWindow();
            //marker.on(GoogleMapsEvent.INFO_CLICK).subscribe((params: any) => {
            //    const marker: Marker = <Marker>params[1];
            //    this.openSignal(marker.get("id"));

            //});


            //<h3 onClick="window.ionicPageRef.zone.run(function () { window.ionicPageRef.component.openSignal(${marker.get("id")}) })" > ${ marker.get("shortDescription") } </h3>
            const frame: HTMLElement = document.createElement('div');
            frame.innerHTML = `
            <div>
                <h3 onClick="window.ionicPageRef.zone.run(function () { window.ionicPageRef.component.openSignal(${marker.get("id")}) })" > ${marker.get("shortDescription") } </h3>
                <div>${marker.get("category")}</div>
                <div>${marker.get("status")}</div>
                <div>${marker.get("timestamp")}</div>
            </div>`;

            this.htmlInfoWindow.setContent(frame, {
                width: "250px"
            });
            this.htmlInfoWindow.open(marker);
        });
    }

    openSignal(id: number) {
        this.nav.navigateForward(`/signal/details/${id}/false`);
    }

}
