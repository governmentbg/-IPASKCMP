import { Injectable } from '@angular/core';
import { ConfigService } from '../config/config.service';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class MessageService {

    constructor(private http: HttpClient,
        private config: ConfigService,) { }

    getMessages(take: number, skip: number): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Message/GetMessages?takeCount=${take}&skipCount=${skip}`).toPromise()
                .then(res => {
                    resolve(res);
                }), error => {
                    reject(error);
                };
        });
    }

    getMessage(id: number): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.http.get(`${this.config.BASE_URL}/Message/GetMessage/${id}`).toPromise()
                .then(res => {
                    resolve(res);
                }, error => {
                    reject(error);
                });
        });
    }
}
