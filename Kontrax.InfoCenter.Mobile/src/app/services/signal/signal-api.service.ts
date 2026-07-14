import { Injectable } from '@angular/core';
import { SignalDataService } from '../singal/signal-data.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config.service';
import { FileLoaderService } from '../files/file-loader.service';
import { ILatLng } from '@ionic-native/google-maps';

@Injectable({
    providedIn: 'root'
})
export class SignalApiService {

    constructor(private signalDataService: SignalDataService,
        private http: HttpClient,
        private config: ConfigService,
        private fileLoaderService: FileLoaderService) {
    }

    sendFeedback(id: number, feedback: number, reason: string): Promise<boolean> {
        return new Promise<boolean>(async resolve => {
            const formData = new FormData();
            formData.append('id', id.toString());
            formData.append('feedback', feedback.toString());
            formData.append('reason', reason.toString());

            this.http.post(`${this.config.BASE_URL}/Signal/Feedback`, formData).subscribe(res => {
                resolve(true);
            }, error => {
                console.log(JSON.stringify(error));
                resolve(false);
            });
        });
    }

    send(): Promise<boolean> {
        return new Promise<boolean>(async resolve => {
            const formData = new FormData();
            formData.append('categoryId', this.signalDataService.categoryId.toString());
            formData.append('scriptId', this.signalDataService.scriptId.toString());
            //console.log('Location: ');
            //console.log(this.signalDataService.location);

            formData.append('lng', this.signalDataService.location.lng.toString());
            formData.append('lat', this.signalDataService.location.lat.toString());

            formData.append('shortDescription', this.signalDataService.shortDescription);
            formData.append('longDescription', this.signalDataService.longDescription);
            formData.append('isNotificationAllowed', this.signalDataService.isNotificationAllowed.toString());
            formData.append('geolocationAddress', this.signalDataService.geolocationAddress);
            formData.append('surveyDataJson', this.signalDataService.surveyDataJson);
            formData.append('nearestSignalId', this.signalDataService.nearestSignalId);

            if (this.signalDataService.address) {
                formData.append('city', this.signalDataService.address.city);
                formData.append('residentialArea', this.signalDataService.address.residentialArea);
                formData.append('street', this.signalDataService.address.street);
                formData.append('streetNumber', this.signalDataService.address.streetNumber);
                formData.append('neighbourhood', this.signalDataService.address.neighborhood);
                formData.append('floor', this.signalDataService.address.floor);
                formData.append('appartment', this.signalDataService.address.apartment); // TODO: apPartment not apartment
            }

            // TODO: File size...
            const filePaths = this.signalDataService.files;
            if (filePaths && filePaths.length > 0) {
                const files = await this.fileLoaderService.getMultipleFiles(filePaths);
                for (let i = 0; i < files.length; i++) {
                    formData.append('files', files[i], files[i].name);
                }
            }

            this.http.post(`${this.config.BASE_URL}/Signal/Add`, formData).subscribe(res => {
                resolve(true);
            }, error => {
                console.log('Signal POST error');
                console.log(JSON.stringify(error));
                resolve(false);
            });
        });
    }

    getSignals(take: number, skip: number): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Signal/GetSignals?takeCount=${take}&skipCount=${skip}`).toPromise()
                .then(res => {
                    //console.log('signals');
                    //console.log(res);
                    resolve(res);
                }), error => {
                    reject(error);
                };
        });
    }

    getAllSignals(): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Signal/GetAllSignals?count=1000`).toPromise()
                .then(res => {
                    //console.log('signals');
                    //console.log(res);
                    resolve(res);
                }), error => {
                    reject(error);
                };
        });
    }

    getSignalDetails(id: number): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Signal/GetSignalDetails/${id}`).toPromise()
                .then(res => {
                    resolve(res);
                }, error => {
                    reject(error);
                });
        });
    }

    getNearestSignals(location: ILatLng): Promise<any[]> {
        return new Promise<any[]>(resolve => {
            this.http
                .get(`${this.config.BASE_URL}/Report/FindNearestSignals?location=${location.lat},${location.lng}`)
                .subscribe((res: any[]) => {
                    resolve(res);
                });
        });
    }
}
