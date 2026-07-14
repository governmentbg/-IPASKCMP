import { Injectable } from '@angular/core';
import { ConfigService } from '../config/config.service';
import { HttpClient } from '@angular/common/http';

import { map } from 'rxjs/operators';

@Injectable({
    providedIn: 'root'
})
export class SurveyService {

    constructor(private config: ConfigService,
                private http: HttpClient) {
    }

    getQuestionsForScript(scriptId: number): Promise<any[]> {
        return new Promise<any>(((resolve, reject) => {
            this.http.get<string>(`${this.config.BASE_URL}/Survey/GetQuestionsForScript/${scriptId}`)
                .pipe(map(res => JSON.parse(res)))
                //.map(res => JSON.parse(res))
                .subscribe(res => {
                resolve(res);
            }, error => {
                reject();
            });
        }));
    }
}
