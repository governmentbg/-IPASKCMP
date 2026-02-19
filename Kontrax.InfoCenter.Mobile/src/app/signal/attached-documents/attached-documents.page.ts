import { Component, OnInit } from '@angular/core';
import { IonItemSliding, NavController, Platform, AlertController } from '@ionic/angular';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { Camera, CameraOptions } from '@ionic-native/camera/ngx';
import { FileLoaderService } from '../../services/files/file-loader.service';
import { FileChooser } from '@ionic-native/file-chooser/ngx';
import { ConfigService } from '../../services/config/config.service';
import { DocumentPicker } from '@ionic-native/document-picker/ngx';


@Component({
    selector: 'app-attached-documents',
    templateUrl: './attached-documents.page.html',
    styleUrls: ['./attached-documents.page.scss'],
})
export class AttachedDocumentsPage implements OnInit {
    files: any[] = [];
    loading: boolean = false;
    filesMaxSize: number;
    currentFilesSize: number = 0;

    constructor(private signalDataService: SignalDataService,
        private nav: NavController,
        private camera: Camera,
        private fileLoader: FileLoaderService,
        private fileChooser: FileChooser,
        private config: ConfigService,
        private platform: Platform,
        private alertController: AlertController,
        private documentPicker: DocumentPicker) {
        this.filesMaxSize = this.config.MAX_FILES_SIZE;
    }

    ngOnInit() {
        const filesPaths = this.signalDataService.files;
        for (let i = 0; i < filesPaths.length; i++) {
            this.getFileFromUri(filesPaths[i]);
        }
    }

    goForward(): void {
        this.nav.navigateForward('/signal/send');
    }

    pickImage() {
        const options: CameraOptions = {
            quality: 100,
            sourceType: this.camera.PictureSourceType.PHOTOLIBRARY,
            destinationType: this.platform.is("android") ? this.camera.DestinationType.NATIVE_URI : this.camera.DestinationType.FILE_URI,
            encodingType: this.camera.EncodingType.JPEG,
            mediaType: this.camera.MediaType.PICTURE
        }
        this.camera.getPicture(options).then((uri) => {
            // imageData is either a base64 encoded string or a file URI
            // If it's base64 (DATA_URL):
            // let base64Image = 'data:image/jpeg;base64,' + imageData;
            this.loading = true;

            this.signalDataService.files.push(uri);
            this.fileLoader.getBase64(uri).then(async base64 => {
                const file = {
                    base64: base64,
                    name: await this.fileLoader.getFileNameFromUri(uri),
                    size: await this.fileLoader.getFileSize(uri),
                    contentType: 'image/jpeg'
                };
                this.pushNewFile(file, file.contentType, uri, base64);
                this.loading = false;
            }),
                (err) => {
                    console.log(err);
               };
        }, (err) => {
                console.log(err);
        });
    }

    takePicture(): void {
        this.camera.getPicture({
            destinationType: this.camera.DestinationType.NATIVE_URI// DATA_URL
        }).then(uri => {
            
            if (this.platform.is('android') || this.platform.is('ios')) {
                this.loading = true;
                this.signalDataService.files.push(uri);
                this.fileLoader.getBase64(uri).then(async base64 => {
                    const file = {
                        base64: base64,
                        name: await this.fileLoader.getFileNameFromUri(uri),
                        size: await this.fileLoader.getFileSize(uri),
                        contentType: 'image/jpeg'
                    };
                    this.pushNewFile(file, file.contentType, uri, base64);
                    this.loading = false;
                });
            }
            else if (this.platform.is('cordova')) {
                // uri е base64 в случая на browser Платформа
                this.loading = true;
                this.signalDataService.files.push(uri);

                const file = {
                    base64: "data:image/jpeg;base64," + uri,
                    name: 'snapshot.jpeg',
                    size: uri.length,
                    contentType: 'image/jpeg'
                };
                this.pushNewFile(file, file.contentType, uri, "data:image/jpeg;base64," + uri);
                this.loading = false;

            }
        }).catch(async e => {
            console.log(e);
            if (e != "No Image Selected") {
                const alert = await this.alertController.create({
                    header: 'Камера',
                    message: 'Възникна грешка с камерата',
                    buttons: ['OK']
                });

                await alert.present();
            }
        });
    }

    async getFileFromFileSystem(): Promise<void> {
        if (this.platform.is('android')) {
            this.fileChooser.open().then(uri => {
                console.log('Android file uri from fileChooser');
                console.log(uri);
                this.signalDataService.files.push(uri);
                this.getFileFromUri(uri);
            })
                .catch(async e => {
                    console.log(e);
                    if (e != "User canceled.") {
                        const alert = await this.alertController.create({
                            header: 'Файл',
                            message: 'Възникна грешка при прикачване на файл',
                            buttons: ['OK']
                        });

                        await alert.present();
                    }
                });
        }
        else
            if (this.platform.is('ios')) {
                this.documentPicker.getFile('all').then(uri => {
                    console.log('iOS file uri from documentPicker');
                    console.log(uri);
                    this.signalDataService.files.push(uri);
                    this.getFileFromUri(uri);
                })
                    .catch(async e => {
                        console.log(e);
                        const alert = await this.alertController.create({
                            header: 'Файл',
                            message: 'Възникна грешка при прикачване на файл',
                            buttons: ['OK']
                        });

                        await alert.present();
                    });
        }
        else {
            const alert = await this.alertController.create({
                header: 'Файл',
                message: 'Тази платформа не се поддържа',
                buttons: ['OK']
            });

            await alert.present();
        }
    }

    getFileFromUri(uri: string) {
        this.fileLoader.getFileTypeAndName(uri).then(file => {
            this.loading = true;
            console.log(file.contentType);
            switch (file.contentType) {
                case 'image/jpeg':
                    this.fileLoader.getBase64(uri).then(base64 => {
                        this.pushNewFile(file, file.contentType, uri, base64);
                        this.loading = false;
                    }).catch(e => {
                        console.log(e);
                    });
                    break;
                case 'application/pdf':
                    this.pushNewFile(file, file.contentType, uri, '');
                    this.loading = false;
                    break;
                case 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': // .xlsx
                    this.pushNewFile(file, file.contentType, uri, '');
                    this.loading = false;
                    break;
                case 'application/vnd.openxmlformats-officedocument.wordprocessingml.document': // .docs
                    this.pushNewFile(file, file.contentType, uri, '');
                    this.loading = false;
                    break;
                default:
                    this.pushNewFile(file, 'unknown', uri, '');
                    this.loading = false;
                    break;
            }
        })
            .catch(e => {
                console.log(e);
        });
    }

    removeFile(slidingItem: IonItemSliding, file) {
        slidingItem.close();
        this.currentFilesSize -= parseFloat(this.getMBfromBytes(file.realSize));

        let index = 0;
        for (let i = 0; i < this.files.length; i++) {
            if (file.uri === this.files[i].uri) {
                index = i;
            }
        }
        this.files.splice(index, 1);

        let fileUriIndex = 0;
        for (let i = 0; i < this.signalDataService.files.length; i++) {
            if (file.uri === this.signalDataService.files[i]) {
                fileUriIndex = i;
            }
        }
        this.signalDataService.files.splice(fileUriIndex, 1);
    }

    resizeImage(file) {
        // TODO:
    }

    private pushNewFile(file: any, contentType: string = 'unknown', uri, base64: string = '') {
        this.files.push({
            base64: base64,
            uri: uri,
            name: file.name,
            size: this.formatBytes(file.size),
            realSize: file.size,
            contentType: contentType
        });
        this.currentFilesSize += parseFloat(this.getMBfromBytes(file.size));
        console.log('current files size');
        console.log(this.currentFilesSize);
    }

    private formatBytes(bytes) {
        if (bytes < 1024) {
            return bytes + ' B';
        }
        else if (bytes < 1048576) {
            return (bytes / 1024).toFixed(3) + ' KB';
        }
        else if (bytes < 1073741824) {
            return (bytes / 1048576).toFixed(3) + ' MB';
        }
        else {
            return (bytes / 1073741824).toFixed(3) + ' GB';
        }
    }

    private getMBfromBytes(bytes) {
        return (bytes / 1048576).toFixed(3);
    }

}
