import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SettingsService } from '../../services/settings/settings.service';
import { LoadingController, ToastController } from '@ionic/angular';

@Component({
    selector: 'app-account',
    templateUrl: './account.page.html',
    styleUrls: ['./account.page.scss'],
})
export class AccountPage implements OnInit {
    accountForm: FormGroup;
    submitted: boolean = false;
    isLoading: boolean = false;
    loadedUserData: boolean = false;

    constructor(private formBuilder: FormBuilder,
                private settingsService: SettingsService,
                private loadingController: LoadingController,
                private toastController: ToastController) {
    }

    ngOnInit() {
        this.settingsService.getUserProfileData().then(userData => {
            this.accountForm = this.formBuilder.group({
                fullName: [userData.fullName, Validators.required],
                phone: [userData.phone],
                email: [{ value: userData.email, disabled: true }]
            });
            this.loadedUserData = true;
        }, error => {
            // TODO: Check if there is an internet connection and show some error message
        });
    }

    async save() {
        this.submitted = true;
        this.isLoading = true;

        this.accountForm.controls['fullName'].setValue(this.accountForm.controls['fullName'].value.toString().trim());

        if (this.accountForm.valid) {
            const loading = await this.loadingController.create({
                translucent: true
            });
            loading.present();

            let objectToSend: any = {};
            Object.keys(this.accountForm.controls).forEach(name => {
                const control = this.accountForm.get(name);
                objectToSend[`${name}`] = control.value;
            });
            this.settingsService.updateUserProfile(objectToSend).then(async success => {
                if (success) {
                    const toast = await this.toastController.create({
                        message: 'Успешно променени данни',
                        color: 'success',
                        duration: 2000
                    });
                    toast.present();
                    loading.dismiss();
                } else {
                    // TODO: Show some error message
                    loading.dismiss();
                }
                this.isLoading = false;
            });
        }
    }

    openNewBrowser(url: string) {
        window.open(url, '_system', 'location=yes');
    }

}
