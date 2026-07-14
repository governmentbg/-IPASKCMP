import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config.service';

@Injectable({
    providedIn: 'root'
})
export class NomenclaturesService {

    constructor(private  http: HttpClient,
                private config: ConfigService) {
    }

    getCategoreis(): Promise<any> {
        return new Promise(resolve => {
           this.http.get(`${this.config.BASE_URL}/Categories/Get`).subscribe(res => {
               resolve(res);
           }) ;
        });
    }
    getTypes(categoryId): Promise<any> {
        return new Promise<any>(resolve => {
           this.http.get(`${this.config.BASE_URL}/Scripts/Get/${categoryId}`).subscribe(res => {
               resolve(res);
           });
        });
    }
}
