import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { SignalApiService } from '../../services/signal/signal-api.service';
import { NavController, Platform, ToastController } from '@ionic/angular';
import { ConfigService } from '../../services/config/config.service';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-feedback',
  templateUrl: './feedback.page.html',
  styleUrls: ['./feedback.page.scss'],
})
export class FeedbackPage implements OnInit {
    id: number;
    signal: any;
    feedback: number = 1;
    loading: boolean = true;
    base_www: string;
    formGroup: FormGroup;

    constructor(private activatedRoute: ActivatedRoute,
        private signalApiService: SignalApiService,
        private platform: Platform,
        private config: ConfigService,
        private formBuilder: FormBuilder,
        private nav: NavController,
        private toastController: ToastController
    )
    {
        this.id = this.activatedRoute.snapshot.params['id'];
        this.base_www = this.config.BASE_WWW;
    }

    ngOnInit() {
        this.formGroup = this.formBuilder.group({
            feedback: ['', Validators.required],
            reason: ['', Validators.required],
        });
        this.formGroup.controls['feedback'].setValue('1');
        this.signalApiService.getSignalDetails(this.id).then(async signalDetails => {
            this.signal = signalDetails;
            this.loading = false;
        }).catch(e => {
            this.loading = false;
        });
    }

    sendFeedback() {
        this.signalApiService.sendFeedback(this.id, this.formGroup.controls['feedback'].value, this.formGroup.controls['reason'].value)
            .then(() => {
                this.toastController.create({
                    message: 'Успешно подадена обратна връзка',
                    duration: 3000,
                    position: 'bottom',
                    color: 'success'
                }).then((toast) => {
                    toast.present();
                });
                this.nav.navigateForward(`/signal/details/${this.id}`);
            }
            ).catch(() => {
                this.toastController.create({
                    message: 'Грешка при подаване на обратна връзка',
                    duration: 3000,
                    position: 'bottom',
                    color: 'danger'
                }).then((toast) => {
                    toast.present();
                });
            });

    }

    feedbackChanged(event) {
        const index = event.target.value;
        this.formGroup.controls['feedback'].setValue(index);
    }

}
