import { Component, OnInit } from '@angular/core';
import { NavController, LoadingController, Platform, AlertController} from '@ionic/angular';
import { AuthService } from '../services/auth/auth.service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Facebook, FacebookLoginResponse } from '@ionic-native/facebook/ngx';
import { GooglePlus } from '@ionic-native/google-plus/ngx';
declare var cordova: any; 

@Component({
    selector: 'app-login',
    templateUrl: './login.page.html',
    styleUrls: ['./login.page.scss'],
})
export class LoginPage implements OnInit {
    loginForm: FormGroup;
    submitted: boolean = false;
    public isAndroid = this.platform.is('android');
    public isIOS = this.platform.is('ios');

    constructor(private nav: NavController,
        private authService: AuthService,
        private loadingController: LoadingController,
        private formBuilder: FormBuilder,
        private platform: Platform,
        private fb: Facebook,
        private googlePlus: GooglePlus,
        private alertController: AlertController) {
    }

    openNewBrowser(url: string) {
        window.open(url, '_system', 'location=yes');
    }
        
    ngOnInit(): void {
        this.loginForm = this.formBuilder.group({
            userName: ['', Validators.required],
            password: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]],
        });
    }

    async login() {
        this.submitted = true;
        if (this.loginForm.valid) {
            const loading = await this.loadingController.create({
                translucent: true
            });
            loading.present();

            let userCredentials: any = {};
            Object.keys(this.loginForm.controls).forEach(name => {
                const control = this.loginForm.get(name);
                userCredentials[`${name}`] = control.value;
            });

            this.authService.login(userCredentials).then(async isLoggedIn => {
                if (isLoggedIn) {
                    loading.dismiss();
                    this.nav.navigateRoot('/');
                } else {
                    loading.dismiss();
                }
            }, async err => {
                loading.dismiss();
            });
        }
    }

    goToRegister() {
        this.nav.navigateForward('/register');
    }

    async loginFacebookAction() {
        // Login with permissions
        this.fb.getLoginStatus().then((state) => {
            console.log(state.status);
            if (state.status == 'connected') {
                console.log('after connected');                
                // Already logged in to FB so pass credentials to provider
                // The connection was successful
                // Get user ID and Token
                var fb_id = state.authResponse.userID;
                var fb_token = state.authResponse.accessToken;

                // Get user infos from the API
                this.fb.api("/me?fields=name,email", []).then(async (user) => {
                    console.log('after me');
                    // Get the connected user details
                    var name = user.name;
                    var email = user.email;

                    console.log("=== USER INFOS ===");
                    console.log("User Id : " + fb_id);
                    console.log("Name : " + name);
                    console.log("Email : " + email);

                    // => Open user session and redirect to the next page
                    let userCredentials: any = { provider: "facebook", providerUserId: fb_id, token: fb_token };
                    const loading = await this.loadingController.create({
                        translucent: true
                    });
                    loading.present();

                    this.authService.externalLogin(userCredentials).then(async isLoggedIn => {
                        if (isLoggedIn) {
                            loading.dismiss();
                            this.nav.navigateRoot('/');
                        } else {
                            loading.dismiss();
                        }
                    }, async err => {
                        loading.dismiss();
                    });
                })
                .catch(async err => {
                    console.error(err);
                });
            }
            else {
                console.log('try to login');                
                this.fb.login(['public_profile', 'email'])
                    .then((res: FacebookLoginResponse) => {
                        console.log('fb.login after');
                        // The connection was successful
                        if (res.status == "connected") {

                            // Get user ID and Token
                            var fb_id = res.authResponse.userID;
                            var fb_token = res.authResponse.accessToken;

                            // Get user infos from the API
                            this.fb.api("/me?fields=name,email", []).then(async (user) => {

                                // Get the connected user details
                                var name = user.name;
                                var email = user.email;

                                console.log("=== USER INFOS ===");
                                console.log("User Id : " + fb_id);
                                console.log("Name : " + name);
                                console.log("Email : " + email);

                                // => Open user session and redirect to the next page
                                let userCredentials: any = { provider: "facebook", providerUserId: fb_id, token: fb_token };
                                const loading = await this.loadingController.create({
                                    translucent: true
                                });
                                loading.present();

                                this.authService.externalLogin(userCredentials).then(async isLoggedIn => {
                                    if (isLoggedIn) {
                                        loading.dismiss();
                                        this.nav.navigateRoot('/');
                                    } else {
                                        loading.dismiss();
                                    }
                                }, async err => {
                                    loading.dismiss();
                                });
                            });

                        }
                        // An error occurred while loging-in
                        else {
                            console.log("An error occurred...");
                        }

                    })
                    .catch(async (e) => {
                        console.log('Error logging into Facebook', e);
                        const alert = await this.alertController.create({
                            header: 'Вход',
                            message: 'Възникна грешка с комуникацията с Facebook',
                            buttons: ['OK']
                        });

                        await alert.present();
                    });
            }
        });
    }

    loginGoogleAction() {
        this.googlePlus.login({
            'webClientId': '...'
        })
            .then(async res => {
                console.log(res)
                let userCredentials: any = { provider: "google", providerUserId: res.userId, token: res.accessToken };
                const loading = await this.loadingController.create({
                    translucent: true
                });
                loading.present();
                this.authService.externalLogin(userCredentials).then(async isLoggedIn => {
                    if (isLoggedIn) {
                        loading.dismiss();
                        this.nav.navigateRoot('/');
                    } else {
                        loading.dismiss();
                    }
                }, async err => {
                    loading.dismiss();
                });
            })
            .catch(async err => {
                console.error(err);
                const alert = await this.alertController.create({
                    header: 'Вход',
                    message: 'Възникна грешка с комуникацията с Google',
                    buttons: ['OK']
                });

                await alert.present();
            });
    }

    loginAppleAction() {
        var self = this;
        cordova.plugins.SignInWithApple.signin(
            { requestedScopes: [0, 1] },
              async function (res) {
                let userCredentials: any = { provider: "apple", providerUserId: res.user, token: res.identityToken, fullName: res.fullName.givenName + ' ' + res.fullName.familyName };
                  const loading = await self.loadingController.create({
                      translucent: true
                  });
                  loading.present();
                  self.authService.externalLogin(userCredentials).then(async isLoggedIn => {
                      if (isLoggedIn) {
                          loading.dismiss();
                          self.nav.navigateRoot('/');
                      } else {
                          loading.dismiss();
                      }
                  }, async err => {
                          console.log(err);
                          loading.dismiss();
                          const alert = await self.alertController.create({
                              header: 'Вход',
                              message: 'Възникна грешка с комуникацията с Apple',
                              buttons: ['OK']
                          });

                          await alert.present();
                  })
                      .catch(e => {
                          loading.dismiss();
                          console.log(e);
                      });
            },
            function (err) {
                console.log(JSON.stringify(err))
            }
        )
    }
}
