import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { LoadingController, ToastController } from '@ionic/angular';
import { SettingsService } from '../../services/settings/settings.service';

@Component({
    selector: 'app-change-password',
    templateUrl: './change-password.page.html',
    styleUrls: ['./change-password.page.scss'],
})
export class ChangePasswordPage implements OnInit {
    submitted: boolean = false;
    isLoading: boolean = false;
    formGroup: FormGroup;

    constructor(private formBuilder: FormBuilder,
                private loadingController: LoadingController,
                private settingsService: SettingsService,
                private toastController: ToastController) {
    }

    ngOnInit() {
        this.formGroup = this.formBuilder.group({
           oldPassword: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]],
           newPassword: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]],
           confirmPassword: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]]
        });
    }

    async changePassword() {
        this.submitted = true;
        this.isLoading = true;

        let loading = await this.loadingController.create({
            translucent: true
        });
        loading.present();

        let objectToSend: any = {};
        Object.keys(this.formGroup.controls).forEach(name => {
            const control = this.formGroup.get(name);
            objectToSend[`${name}`] = control.value;
        });

        this.settingsService.changePassword(objectToSend).then(async success => {
           if (success) {
               const toast = await this.toastController.create({
                   message: 'Успешно променена парола',
                   color: 'success',
                   duration: 3000
               });
               toast.present();
           } else {

           }

           loading.dismiss();
           this.isLoading = false;
        });
    }

}
