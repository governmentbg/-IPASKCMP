import { Injectable } from '@angular/core';
import { ILatLng } from '@ionic-native/google-maps';
import { Address } from '../../models/address';

@Injectable({
    providedIn: 'root'
})
export class SignalDataService {
    public categoryId: number;
    public scriptId: number;
    public location: ILatLng;
    public geolocationAddress: string;
    public address: Address;
    public shortDescription: string;
    public longDescription: string;
    public isNotificationAllowed: boolean;
    public surveyData: string;
    public surveyDataJson: string;
    public files: string[];
    public nearestSignals: any[];
    public nearestSignalId: string;

    constructor() {
        this.files = [];
        this.nearestSignals = [];
    }

    reset(): void {
        this.categoryId = 0;
        this.scriptId = 0;
        //this.location = null;
        this.geolocationAddress = '';
        this.address = new Address();
        this.shortDescription = '';
        this.longDescription = '';
        this.isNotificationAllowed = false;
        this.surveyData = '';
        this.nearestSignalId = '';
        this.surveyDataJson = '';
        this.files = [];
        this.nearestSignals = [];
    }
}
