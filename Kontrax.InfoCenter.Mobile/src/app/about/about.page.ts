import { Component, OnInit } from '@angular/core';
import { AppVersion } from '@ionic-native/app-version/ngx';
import { Platform } from '@ionic/angular';

@Component({
  selector: 'app-about',
  templateUrl: './about.page.html',
  styleUrls: ['./about.page.scss'],
})
export class AboutPage implements OnInit {

    AppName: string;
    PackageName: string;
    VersionCode: string | number;
    VersionNumber: string;

    constructor(private appVersion: AppVersion,
                private platform: Platform) { }

    openNewBrowser(url: string) {
        window.open(url, '_system', 'location=yes');
    }

    ngOnInit() {
        this.platform.ready().then(() => {
            if (this.platform.is('ios') || this.platform.is('android')) {
                this.appVersion.getAppName().then(value => {
                    this.AppName = value;
                }).catch(err => {
                    console.log(err);
                });
                this.appVersion.getPackageName().then(value => {
                    this.PackageName = value;
                }).catch(err => {
                    console.log(err);
                });
                this.appVersion.getVersionCode().then(value => {
                    this.VersionCode = value;
                }).catch(err => {
                    console.log(err);
                });
                this.appVersion.getVersionNumber().then(value => {
                    this.VersionNumber = value;
                }).catch(err => {
                    console.log(err);
                });
            }
            else {
                this.AppName = "Контактен център";
                this.PackageName = "bg.kontrax.infocenter";
                this.VersionCode = "1Т";
                this.VersionNumber = "1.0.0Т"
            }
        });
    }
  }


