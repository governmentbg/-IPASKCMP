import { Component, OnInit, ViewChild } from '@angular/core';

import { Platform, NavController, ToastController, AlertController, IonRouterOutlet } from '@ionic/angular';
import { SplashScreen } from '@ionic-native/splash-screen/ngx';
import { StatusBar } from '@ionic-native/status-bar/ngx';
import { AuthService } from './services/auth/auth.service';
import { Storage } from '@ionic/storage';
import { FCM } from "cordova-plugin-fcm-with-dependecy-updated/ionic"
import { INotificationPayload } from 'cordova-plugin-fcm-with-dependecy-updated/typings/INotificationPayload';

@Component({
    selector: 'app-root',
    templateUrl: 'app.component.html'
})
export class AppComponent implements OnInit {
    lastTimeBackPress = 0;
    timePeriodToExit = 3000;
    dark = false;
    @ViewChild(IonRouterOutlet) routerOutlet: IonRouterOutlet;

    constructor(
        private platform: Platform,
        private splashScreen: SplashScreen,
        private statusBar: StatusBar,
        private nav: NavController,
        private authService: AuthService,
        private toastCtrl: ToastController,
        private alertController: AlertController,
        private storage: Storage
    ) {
        this.initializeApp();
    }

    ngOnInit(): void {

    }

    async initializeApp(): Promise<void> {
        var self = this;
        this.platform.ready().then(async () => {

            const pushPayload: INotificationPayload = await FCM.getInitialPushPayload(); 
            if (pushPayload !== null) {
                if (pushPayload.type === 'news') {
                    // Отворено с нотификация за нова Новина
                    this.nav.navigateForward(`/message/details/${pushPayload.id}`);
                }
            }

            FCM.getToken().then(token => {
                //alert(token);
                // Запазване на token-a в backend-a
            }, error => { console.log(error) });

            FCM.onNotification().subscribe(data => {
                console.log(JSON.stringify(data));
                if (data.wasTapped) {
                    //alert("Received in background");
                } else {
                    //alert("Received in foreground");
                };
                if (data.type === 'news') {
                    // Новина
                    this.nav.navigateForward(`/message/details/${data.id}`);
                }

            });

            this.splashScreen.hide();
            self.dark = await this.storage.get("dark-mode");
            if (this.platform.is('android')) {
                this.statusBar.backgroundColorByHexString('#002071');
            } else {
                this.statusBar.styleDefault();
            }
            if (this.platform.is('android')) {

                this.platform.backButton.subscribeWithPriority(-1, async () => {
                    if (!this.routerOutlet.canGoBack()) {
                        //if (window.location.pathname == "/home" || window.location.pathname == "/login") {
                        if (new Date().getTime() - this.lastTimeBackPress < this.timePeriodToExit) {
                            navigator['app'].exitApp();
                        } else {
                            let toast = await this.toastCtrl.create({
                                message: 'Натиснете отново за изход от приложението',
                                duration: 3000,
                                position: 'bottom'
                            });
                            toast.present();
                            this.lastTimeBackPress = new Date().getTime();
                        }
                    }
                    else {
                        //this.nav.pop();
                    }
                });
            }
        });
    }

    async setMode(): Promise<void> {
        this.storage.set("dark-mode", this.dark);
    }

    async logout(): Promise<void> {
        const alert = await this.alertController.create({
            header: 'Изход от акаунт',
            message: 'Ще бъдете разлогнати от текущия си акаунт',
            buttons: [
                {
                    text: 'Отказ',
                    role: 'cancel',
                    cssClass: 'secondary',
                    handler: (blah) => {

                    }
                }, {
                    text: 'ОК',
                    handler: () => {
                        this.authService.logout();
                        this.nav.navigateRoot(['/login']);
                    }
                }
            ]
        });

        await alert.present();
    }
}
