import { Component, OnInit } from '@angular/core';
import { AuthService } from '../services/auth/auth.service';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { LoadingController, AlertController } from '@ionic/angular';
import { Router } from '@angular/router';

@Component({
    selector: 'app-register',
    templateUrl: './register.page.html',
    styleUrls: ['./register.page.scss']
})
export class RegisterPage implements OnInit {
    submitted: boolean = false;
    loading: boolean = false;
    registerForm: FormGroup;

    constructor(private authService: AuthService,
        private formBuilder: FormBuilder,
        private loadingController: LoadingController,
        private router: Router,
        private alertController: AlertController) {
    }

    validation_messages = {
        'username': [
            { type: 'required', message: 'Потребителското име е задължително.' },
            { type: 'minlength', message: 'Потребителското име трябва да е поне 5 знака.' },
            { type: 'maxlength', message: 'Потребителското име не може да надхвърля 25 знака.' },
            { type: 'pattern', message: 'Потребителското име може да съдържа само букви и цифри.' },
            { type: 'validUsername', message: 'Това потребителско име е вече заето.' }
        ],
        'fullName': [
            { type: 'required', message: 'Паролата е задължителна.' }
        ],
        'password': [
            { type: 'required', message: 'Паролата е задължителна.' },
            { type: 'minlength', message: 'Потребителското име трябва да е поне 5 знака.' },
        ],
        'email': [
            { type: 'required', message: 'E-mail–ът е задължителен.' },
            { type: 'email', message: 'Невалиден e-mail' }
        ]
    }

    ngOnInit() {
        this.registerForm = this.formBuilder.group({
            userName: ['', Validators.compose([
                Validators.maxLength(25),
                Validators.minLength(5),
                Validators.pattern('^(?=.*[a-zA-Z])[a-zA-Z0-9]+$'),
                Validators.required
            ])],
            fullName: ['', Validators.required],
            email: ['', [Validators.required, Validators.email]],
            password: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]],
            confirmPassword: ['', Validators.required],
            phone: [''],
            agreeWithTos: [false, Validators.pattern('true')],
            userConsent: [false, Validators.pattern('true')],
            isDomainUser: [false]
        });
    }

    async register() {
        this.submitted = true;
        this.trimWhiteSpaces();
        if (this.registerForm.valid) {
            this.loading = true;
            const loading = await this.loadingController.create({
                translucent: true
            });
            loading.present();

            let objectToSend: any = {};
            Object.keys(this.registerForm.controls).forEach(name => {
                const control = this.registerForm.get(name);
                objectToSend[`${name}`] = control.value;
            });

            this.authService.register(objectToSend).then(async res => {
                if (res && res.success) {
                    loading.dismiss();
                    await this.showEmailConfirmationDialog();
                } else {
                    this.loading = false;
                    loading.dismiss();
                    console.log('Busy: ' + res.busy);
                    if (res.isUsernameBusy) {
                        this.registerForm.controls['userName'].setErrors({ 'busy': true });
                    } else {
                        // TODO: Show some error message
                    }
                }
            });
        }
    }

    trimWhiteSpaces(): void {
        this.registerForm.controls['userName'].setValue(this.registerForm.controls['userName'].value);
        this.registerForm.controls['fullName'].setValue(this.registerForm.controls['fullName'].value);
        this.registerForm.controls['email'].setValue(this.registerForm.controls['email'].value);
        this.registerForm.controls['password'].setValue(this.registerForm.controls['password'].value);
    }

    async showEmailConfirmationDialog() {
        const alert = await this.alertController.create({
            header: 'Регистриран потребител',
            message: 'За да е валиден създадения акаунт, трябва да потвърдите e-mail адреса си, като влезете в e-mail клиента си и натиснете линка за потвърждаване',
            buttons: [
                {
                    text: 'Вход',
                    handler: () => {
                        this.router.navigate(['/login']);
                    }
                }
            ]
        });

        await alert.present();
    }

    openNewBrowser(url: string): void {
        window.open(url, '_system', 'location=yes');
    }

    /*    itemClicked(event) {
            //$event.srcElement.stopPropagation();
            event.stopPropagation();
            event.preventDefault();
        }*/

}
