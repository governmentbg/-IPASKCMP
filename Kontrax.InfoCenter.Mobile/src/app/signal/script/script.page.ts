import { Component, OnInit } from '@angular/core';
import { NomenclaturesService } from '../../services/nomenclatures/nomenclatures.service';
import { NavController, LoadingController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { SurveyService } from '../../services/survey/survey.service';

@Component({
    selector: 'app-script',
    templateUrl: './script.page.html',
    styleUrls: ['./script.page.scss'],
})
export class ScriptPage implements OnInit {
    scripts: any[] = [];
    categoryId: number;

    constructor(private nomenclaturesService: NomenclaturesService,
                private nav: NavController,
                private signalDataService: SignalDataService,
                private loadingController: LoadingController,
                private surveyService: SurveyService) {
        this.categoryId = this.signalDataService.categoryId;
    }

    async ngOnInit() {
        const loading = await this.loadingController.create();
        loading.present();
        this.nomenclaturesService.getTypes(this.categoryId).then(scripts => {
            loading.dismiss();
            this.scripts = scripts;
        });
    }

    scriptSelected(scriptId): void {
        this.signalDataService.scriptId = scriptId;
        this.surveyService.getQuestionsForScript(this.signalDataService.scriptId).then((res: any[]) => {
            this.signalDataService.surveyData = JSON.stringify(res);
            if (res.length < 2) {
                this.nav.navigateForward('/signal/location');
            } else {
                this.nav.navigateForward('/signal/survey');
            }
        });
    }

}
