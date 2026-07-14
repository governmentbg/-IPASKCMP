import { Component, OnInit } from '@angular/core';
import { NavController, Platform } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { Address } from '../../models/address';
import { NativeGeocoder, NativeGeocoderResult, NativeGeocoderOptions } from '@ionic-native/native-geocoder/ngx';
import { Geocoder, GeocoderRequest, GeocoderResult } from '@ionic-native/google-maps';

@Component({
    selector: 'app-confirm-address',
    templateUrl: './confirm-address.page.html',
    styleUrls: ['./confirm-address.page.scss'],
})
export class ConfirmAddressPage implements OnInit {
    address: Address = new Address();
    loading: boolean = false;

    constructor(private signalDataService: SignalDataService,
                private nav: NavController,
        private geocoder: NativeGeocoder,
        private platform: Platform) {
    }

    ngOnInit() {
        console.log(this.platform.platforms);
        if (this.signalDataService.location) {
            this.loading = true;
            let options: NativeGeocoderOptions = {
                useLocale: true,
                defaultLocale: 'bg-BG',
                maxResults: 5
            };

            
            if (this.platform.is('android') || this.platform.is('ios')) {
                this.geocoder.reverseGeocode(this.signalDataService.location.lat, this.signalDataService.location.lng, options)
                    .then((result: NativeGeocoderResult[]) => {
                        console.log('Geocoding: ');
                        console.log(JSON.stringify(result[0]));
                        this.address.city = result[0].locality;
                        this.address.street = result[0].thoroughfare;
                        this.address.streetNumber = result[0].subThoroughfare;
                        this.signalDataService.geolocationAddress = `${this.address.street} ${this.address.streetNumber}, ${this.address.city}, ${result[0].countryName}`;
                        this.loading = false;
                    }).catch((error: any) => console.log(error));
            }
            else if (this.platform.is('cordova')) {
                let request: GeocoderRequest = {
                    position: { "lat": this.signalDataService.location.lat, "lng": this.signalDataService.location.lng }
                }
                Geocoder.geocode(request).then((results: GeocoderResult[]) => {
                    if (results.length != 0) {
                        console.log('Google maps geocoding: ');
                        console.log(JSON.stringify(results));
                        this.address.city = results[0].locality || "";
                        this.address.street = results[0].thoroughfare || "";
                        this.address.streetNumber = results[0].subThoroughfare || "";
                        this.signalDataService.geolocationAddress = `${this.address.street} ${this.address.streetNumber}, ${this.address.city}, ${results[0].country}`;
                        this.loading = false;
                    }
                });
            }
        }
    }

    goForward(): void {
        this.signalDataService.address = this.address;
        this.nav.navigateForward('/signal/description');
    }

}
