import { Component, OnInit, Inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { HttpClient, HttpEventType } from '@angular/common/http';
import { SignalApiService } from '../../services/signal/signal-api.service';
import { ConfigService } from '../../services/config/config.service';
import { NavController, ModalController, LoadingController } from '@ionic/angular';
import { SocialSharing } from '@ionic-native/social-sharing/ngx';
import { PhotoViewer } from '@ionic-native/photo-viewer/ngx';
import { DOCUMENT } from '@angular/common';
import { darkStyle } from './map-dark-style';
import { SettingsService } from '../../services/settings/settings.service';

import {
    GoogleMap,
    GoogleMaps,
    GoogleMapsAnimation,
    GoogleMapsEvent,
    GoogleMapZoomOptions,
    LatLng,
    Marker,
    MyLocation
} from '@ionic-native/google-maps';
import { Platform } from '@ionic/angular';
import { ImageViewerComponent } from "../../image-viewer/image-viewer.component";
import { File, FileEntry } from '@ionic-native/file/ngx';
import { FileOpener } from '@ionic-native/file-opener/ngx';

@Component({
    selector: 'app-details',
    templateUrl: './details.page.html',
    styleUrls: ['./details.page.scss']
})
export class DetailsPage implements OnInit {
    id: number;
    loading: boolean = true;
    signal: any;
    map: GoogleMap;
    hasMap: boolean = true;
    base_www: string;
    feedbackColor: string;
    feedbackText: string;
    feedbackIcon: string;
    userData: any;

    constructor(@Inject(DOCUMENT) private doc: Document,
        private activatedRoute: ActivatedRoute,
                private signalApiService: SignalApiService,
                private platform: Platform,
                private config: ConfigService,
        private modalController: ModalController,
        private settingsService: SettingsService,
        private socialSharing: SocialSharing,
        private photoViewer: PhotoViewer,
        private http: HttpClient,
        private file: File,
        private fileOpener: FileOpener,
        private loadingController: LoadingController,
        private nav: NavController,    ) {
        this.id = this.activatedRoute.snapshot.params['id'];
        
        if (this.activatedRoute.snapshot.params['hasMap'] === undefined) {
            this.hasMap = true;
        }
        else {
            this.hasMap = this.activatedRoute.snapshot.params['hasMap'].toLocaleLowerCase() === 'true';
        }
        this.base_www = this.config.BASE_WWW;
    }

    async ngOnInit() {
        const userData = await this.settingsService.getUserProfileData();
        this.userData = userData;
        

        this.signalApiService.getSignalDetails(this.id).then(async signalDetails => {
            this.signal = signalDetails;
            if (this.signal.feedback !== undefined) {
                switch (this.signal.feedback) {
                    case 0:
                        this.feedbackColor = 'success';
                        this.feedbackText = 'Доволен';
                        this.feedbackIcon = 'happy-outline';
                        break;
                    case 1:
                        this.feedbackText = 'Неутрално';
                        this.feedbackIcon = 'remove-circle-outline';
                        break;
                    case 2:
                        this.feedbackColor = 'danger';
                        this.feedbackIcon = 'sad-outline';
                        this.feedbackText = 'Недоволен';
                        break;
                }
            }
            await this.platform.ready();
            if (this.hasMap) {
                await this.loadMap();
            }
            this.loading = false;
        }).catch(e => {
            this.loading = false;
        });
    }

    async loadMap() {
        this.loading = true;
        const appEl = this.doc.querySelector('ion-app');
        let isDark = false;
        let style = [];
        if (appEl.classList.contains('dark-theme')) {
            style = darkStyle;
        }

        this.map = GoogleMaps.create('map_canvas_details', { styles: style });

        const marker: Marker = await this.map.addMarkerSync({
            position: this.signal.location,
            animation: GoogleMapsAnimation.DROP, // BOUNCE
            draggable: false
        });

        this.map.animateCamera({
            target: this.signal.location,
            zoom: 17,
            tilt: 30,
            duration: 1
        });

    }

    async openImage(id, name) {
        var url = this.base_www + '/bg/Image/Index/' + id;
        if (this.platform.is('android')) {
            this.photoViewer.show(url, name, { share: false });
        }
        else {
            var downloadurl = this.base_www + '/bg/Image/Download/' + id;
            const modal = await this.modalController.create({
                component: ImageViewerComponent,
                componentProps: {
                    url: url,
                    downloadurl: downloadurl,
                    name: name
                }
            });
            return await modal.present();
        }
    }

    async openAttachment(id, name) {
        var url = this.base_www + '/bg/ClerkAnswer/GetFile/' + id;
        const alert = await this.loadingController.create({
            message: 'Моля, изчакайте...',
            backdropDismiss: false
        });

        await alert.present();

        this.download(url, name).then(attachment => {
            alert.dismiss();
            console.log(attachment.type);
            this.fileOpener.showOpenWithDialog(attachment.fileEntry.nativeURL, attachment.type)
                .then(() => {
                    // nothing to do actually
                }).catch(e => {
                    // show alert message that file open failed.
                });
        }).catch(e => {
            alert.dismiss();
        });
    }

    /**
      * Download a file from the given url.
      *
      * Params:
      *   url - the URL to download the file from
      * Returns:
      *   A promise which upon resolution returns a dictionary 
      *      {
      *        fileEntry: FileEntry,
      *        type: The content-type string for the file
      *      }
      */
    download(url, fileName): Promise<{ fileEntry: FileEntry, type: string }> {
        return new Promise((resolve, reject) => {

            // Get the file from the given URL argument. Note responseType is set to 'blob'.
            // It can also be set to 'arraybuffer', but response.body will be of different
            // type and needs to be handled slightly differently.
            this.http.get(url, {
                observe: 'events', //ако искам само отговора, то попълваме response
                reportProgress: true,
                responseType: 'blob'
            })
                .subscribe(async (response) => {

                    if (response.type === HttpEventType.DownloadProgress) {
                        const percentDone = Math.round(100 * response.loaded / response.total);
                        console.log(percentDone);
                    }
                    if (response.type === HttpEventType.Response) {
                        // Create /Download folder if it doesn't exist
                        this.file.createDir(this.file.externalRootDirectory, 'Download', true)
                            .then(de => {

                                // Write the downloaded Blob as the file. Note that the file will
                                // be overwritten if it already exists!
                                this.file.writeFile(
                                    de.toURL(),
                                    fileName, response.body,
                                    { replace: true })
                                    .then(fe => {

                                        // All went well, resolve the Promise.
                                        return resolve({
                                            fileEntry: fe,  // FileEntry instance
                                            type: response.body.type  // Content-Type for the file
                                        });

                                    }).catch(err => {

                                        // writeFile failed 
                                        reject(err);

                                    })
                            }).catch(err => {

                                // createDir failed 
                                reject(err);

                            })
                    }
                }, err => {

                    // Download failed 
                    reject(err);

                });
        });
    }

    shareDetails() {
        this.socialSharing.share(this.signal.name, this.signal.name, undefined, this.base_www + "/bg/Signal/Details/" + this.signal.id)
            .then(() => { }
        ).catch(() => {
            // Error!
        });
    }

    feedback() {
        this.nav.navigateForward(`/signal/feedback/${this.id}`);
    }
}
