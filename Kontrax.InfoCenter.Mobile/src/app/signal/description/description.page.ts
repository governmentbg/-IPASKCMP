import { Component, OnInit } from '@angular/core';
import { NavController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { FormGroup, FormBuilder } from '@angular/forms';
import { Validators } from '@angular/forms';

@Component({
    selector: 'app-description',
    templateUrl: './description.page.html',
    styleUrls: ['./description.page.scss'],
})
export class DescriptionPage implements OnInit {
    formGroup: FormGroup;
    submitted: boolean = false;

    constructor(private signalDataService: SignalDataService,
                private nav: NavController,
                private formBuilder: FormBuilder) {
        this.signalDataService.shortDescription = '';
        this.signalDataService.longDescription = '';
    }

    ngOnInit() {
        this.formGroup = this.formBuilder.group({
            shortDescription: ['', Validators.required],
            longDescription: []
        });
    }

    goForward(): void {
        this.submitted = true;
        this.formGroup.controls['shortDescription'].setValue(this.formGroup.controls['shortDescription'].value.toString().trim());
        if (this.formGroup.valid) {
            this.nav.navigateForward('/signal/attached-documents');
        }
    }

    shortDescriptionChanged(value): void {
        this.signalDataService.shortDescription = value;
    }

    longDescriptionChanged(value): void {
        this.signalDataService.longDescription = value;
    }

}
