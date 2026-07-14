import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class ConfigService {
    // Реален сървър
    public BASE_WWW = 'https://call.sofia.bg';
    public BASE_URL = 'https://call.sofia.bg/api'; 
    public GOOGLE_MAPS_ANDROID_API_KEY = '....';
    public GOOGLE_MAPS_IOS_API_KEY = '....';
    public MAX_FILES_SIZE = 20;
}
