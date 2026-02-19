import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Storage } from '@ionic/storage';
import { JwtHelperService } from '@auth0/angular-jwt';
import { ConfigService } from '../config/config.service';
import { ToastController } from '@ionic/angular';

const jwtHelper = new JwtHelperService();

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private TOKEN_KEY = 'AUTH_TOKEN';

    constructor(private http: HttpClient,
                private storage: Storage,
                private config: ConfigService,
                private toastController: ToastController) {
    }

    isAuthenticated(): Promise<boolean> {
        const promise = new Promise<boolean>(resolve => {
            this.checkToken().then(isValid => {
                if (isValid) {
                    resolve(true);
                } else {
                    resolve(false);
                }
            });
        });

        return promise;
    }

    getToken(): Promise<string> {
        const promise = new Promise<string>(resolve => {
            this.storage.get(this.TOKEN_KEY).then(token => {
                if (token) {
                    token = token.replace(/"/g, '');
                    resolve(token);
                } else {
                    resolve(''); // TODO:
                }
            });
        });

        return promise;
    }

    login(userCredentials): Promise<boolean> {
        const promise = new Promise<boolean>((resolve, reject) => {
            this.http.post(`${this.config.BASE_URL}/Account/Login`, userCredentials, {
                responseType: 'text',
                headers: new HttpHeaders()
                    .set('Access-Control-Allow-Origin', '*')
                    .set('Access-Control-Allow-Methods', 'POST, GET, OPTIONS, PUT')
                    .set('Accept', 'application/json')
                    .set('Content-Type', 'application/json')
            }).subscribe(res => {
                if (res) { // TODO: if it is OK, Check if it no empty string or """"
                    this.storage.set(this.TOKEN_KEY, res);
                    resolve(true);
                } else {
                    resolve(false);
                }
            }, async (error) => {
                if (error.status === 400) {
                    await this.showToast('Невалидни данни за вход.');
                } else {
                    await this.showToast('Няма връзка със сървъра.');
                }
                reject();
            });
        });

        return promise;
    }

    externalLogin(userCredentials): Promise<boolean> {
        const promise = new Promise<boolean>((resolve, reject) => {
            this.http.post(`${this.config.BASE_URL}/Account/ExternalLogin`, userCredentials, {
                responseType: 'text',
                headers: new HttpHeaders()
                    .set('Access-Control-Allow-Origin', '*')
                    .set('Access-Control-Allow-Methods', 'POST, GET, OPTIONS, PUT')
                    .set('Accept', 'application/json')
                    .set('Content-Type', 'application/json')
            }).subscribe(res => {
                if (res) { // TODO: if it is OK, Check if it no empty string or """"
                    this.storage.set(this.TOKEN_KEY, res);
                    resolve(true);
                } else {
                    resolve(false);
                }
            }, async (error) => {
                if (error.status === 400) {
                    await this.showToast('Невалидни данни за вход.');
                } else {
                    await this.showToast('Няма връзка със сървъра.');
                }
                reject();
            });
        });

        return promise;
    }

    logout() {
        this.storage.remove(this.TOKEN_KEY);
    }

    register(registerModel: any): Promise<any> {
        const promise = new Promise<any>((resolve) => {
            this.http.post(`${this.config.BASE_URL}/Account/Register`, registerModel, {
                headers: new HttpHeaders()
                    .set('Access-Control-Allow-Origin', '*')
                    .set('Access-Control-Allow-Methods', 'POST, GET, OPTIONS, PUT')
                    .set('Accept', 'application/json')
                    .set('Content-Type', 'application/json')
            }).subscribe(response => {
                // if success resolve true
                console.log(response);
                resolve({
                    success: true
                });
            }, error => {
                resolve({
                    success: false,
                    isUsernameBusy: error.error.isUsernameBusy
                });
            });
        });

        return promise;
    }

    checkToken(): Promise<boolean> {
        const promise = new Promise<boolean>(resolve => {
            this.storage.get(this.TOKEN_KEY).then(token => {
                if (token) {
                    if (jwtHelper.isTokenExpired(token)) {
                        console.log('Token is expired');
                        resolve(false);
                    } else {
                        resolve(true);
                    }
                } else {
                    resolve(false);
                }
            });
        });

        return promise;
    }

    async showToast(message: string) {
        const toast = await this.toastController.create({
            message: message,
            duration: 2000,
            color: 'danger'
        });
        toast.present();
    }
}
