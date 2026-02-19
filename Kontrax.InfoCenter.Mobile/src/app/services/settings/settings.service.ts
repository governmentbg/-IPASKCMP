import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config.service';

@Injectable({
    providedIn: 'root'
})
export class SettingsService {

    constructor(private http: HttpClient,
                private config: ConfigService) {
    }

    getUserProfileData(): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Account/GetAccountSettingsData`).subscribe(userData => {
                if (userData) {
                    resolve(userData);
                } else {
                    reject();
                }
            });
        });
    }

    updateUserProfile(userData: any): Promise<boolean> {
        return new Promise<boolean>((resolve => {
            this.http.put(`${this.config.BASE_URL}/Account/UpdateAccountSettingsData`, userData).subscribe((success) => {
                if (success) {
                    resolve(true);
                } else {
                    resolve(false);
                }
            });
        }));
    }

    changePassword(passwordData: any): Promise<boolean> {
        return new Promise<boolean>(resolve => {
            this.http.put(`${this.config.BASE_URL}/Account/ChangePassword`, passwordData).subscribe(success => {
                if (success) {
                    resolve(true);
                } else {
                    resolve(false);
                }
            });
        });
    }
}
