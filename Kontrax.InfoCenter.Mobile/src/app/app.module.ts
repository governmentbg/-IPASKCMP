import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule, RouteReuseStrategy, Routes } from '@angular/router';

import { IonicModule, IonicRouteStrategy } from '@ionic/angular';
import { SplashScreen } from '@ionic-native/splash-screen/ngx';
import { StatusBar } from '@ionic-native/status-bar/ngx';

import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { IonicStorageModule } from '@ionic/storage';
import { TokenInterceptor } from './interceptors/token.interceptor';
import { CheckUnauthorizedInterceptor } from './interceptors/check-unauthorized.interceptor';
import { File } from '@ionic-native/file/ngx';
import { Facebook } from '@ionic-native/facebook/ngx';
import { GooglePlus } from '@ionic-native/google-plus/ngx';
import { AppVersion } from '@ionic-native/app-version/ngx';
import { PhotoViewer } from '@ionic-native/photo-viewer/ngx';
import { FormsModule } from '@angular/forms';
import { FileOpener } from '@ionic-native/file-opener/ngx';

@NgModule({
    declarations: [AppComponent],
    entryComponents: [],
    imports: [
        BrowserModule,
        IonicModule.forRoot(),
        AppRoutingModule,
        FormsModule,
        HttpClientModule,
        IonicStorageModule.forRoot({driverOrder: ['websql', 'indexeddb', 'sqlite']})

    ],
    providers: [
        StatusBar,
        SplashScreen,
        Facebook,
        GooglePlus,
        AppVersion,
        PhotoViewer,
        {provide: RouteReuseStrategy, useClass: IonicRouteStrategy},
        {
            provide: HTTP_INTERCEPTORS,
            useClass: TokenInterceptor,
            multi: true
        },
        {
            provide: HTTP_INTERCEPTORS,
            useClass: CheckUnauthorizedInterceptor,
            multi: true
        },
        File,
        FileOpener
    ],
    bootstrap: [AppComponent]
})
export class AppModule {
}
