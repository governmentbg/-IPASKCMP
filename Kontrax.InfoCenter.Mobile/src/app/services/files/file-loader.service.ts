import { Injectable } from '@angular/core';
import { File as IonicFileService, FileEntry, IFile } from '@ionic-native/file/ngx';

@Injectable({
    providedIn: 'root'
})
export class FileLoaderService {

    constructor(private ionicFileService: IonicFileService) {
    }

    async getMultipleFiles(filePaths: string[]): Promise<File[]> {
        const fileEntryPromises: Promise<FileEntry>[] = filePaths.map(filePath => {
            return this.ionicFileService.resolveLocalFilesystemUrl(filePath);
        }) as Promise<FileEntry>[];

        const fileEntries: FileEntry[] = await Promise.all(fileEntryPromises);

        const cordovaFilePromises: Promise<IFile>[] = fileEntries.map(fileEntry => {
            return this.convertFileEntryToCordovaFile(fileEntry);
        });

        const cordovaFiles: IFile[] = await Promise.all(cordovaFilePromises);

        const filePromises: Promise<File>[] = cordovaFiles.map(cordovaFile => {
            return this.convertCordovaFileToJavascriptFile(cordovaFile);
        });

        return await Promise.all(filePromises);
    }

    async getSingleFile(filePath: string): Promise<File> {
        const fileEntry: FileEntry = await this.ionicFileService.resolveLocalFilesystemUrl(filePath) as FileEntry;
        console.log(fileEntry.fullPath);
        const cordovaFile: IFile = await this.convertFileEntryToCordovaFile(fileEntry);
        cordovaFile.name = this.getFileName(fileEntry.fullPath);

        return this.convertCordovaFileToJavascriptFile(cordovaFile);
    }

    async getBase64(fileUri: string): Promise<string> {
        return new Promise<string>(async (resolve, reject) => {
            const cordovaFile = await this.getSingleFile(fileUri);
            const reader = new FileReader();
            let name: string = '';
            let blob: Blob;
            reader.onloadend = () => {
                if (reader.error) {
                    reject(reader.error);
                } else {
                    blob = new Blob([reader.result], { type: cordovaFile.type });
                    name = cordovaFile.name;
                    resolve(reader.result.toString());
                }
            };
            reader.readAsDataURL(cordovaFile);
        });
    }

    async getFileTypeAndName(fileUri: string): Promise<any> {
        return new Promise<any>(async resolve => {
            console.log('getFileTypeAndName');
            const fileEntry: FileEntry = await this.ionicFileService.resolveLocalFilesystemUrl(fileUri) as FileEntry;
            const cordovaFile: IFile = await this.convertFileEntryToCordovaFile(fileEntry);
            cordovaFile.name = this.getFileName(fileEntry.fullPath);

            resolve({
                contentType: cordovaFile.type,
                name: cordovaFile.name,
                size: cordovaFile.size
            });
        });
    }

    async getFileSize(fileUri: string): Promise<number> {
        return new Promise<number>(async resolve => {
            const fileEntry: FileEntry = await this.ionicFileService.resolveLocalFilesystemUrl(fileUri) as FileEntry;
            const cordovaFile: IFile = await this.convertFileEntryToCordovaFile(fileEntry);
            resolve(cordovaFile.size);
        });
    }

    getFileName(fullPath: string): string {
        const filename = fullPath.replace(/^.*[\\\/]/, '');
        return filename;
    }

    async getFileNameFromUri(uri: string): Promise<string> {
        const fileEntry: FileEntry = await this.ionicFileService.resolveLocalFilesystemUrl(uri) as FileEntry;
        return this.getFileName(fileEntry.fullPath);
    }

    private convertFileEntryToCordovaFile(fileEntry: FileEntry): Promise<IFile> {
        console.log('convertFileEntryToCordovaFile');
        return new Promise<IFile>((resolve, reject) => {
            fileEntry.file((cordovaFile: IFile) => {
                cordovaFile.name = this.getFileName(fileEntry.fullPath);
                console.log('converted file name for send: ' + cordovaFile.name);
                resolve(cordovaFile);
            }, reject);
        });
    }

    private convertCordovaFileToJavascriptFile(cordovaFile: IFile): Promise<File> {
        return new Promise<File>((resolve, reject) => {
            const reader = new FileReader();
            reader.onloadend = () => {
                if (reader.error) {
                    reject(reader.error);
                } else {
                    const blob: any = new Blob([reader.result], { type: cordovaFile.type });
                    blob.lastModifiedDate = new Date();
                    blob.name = cordovaFile.name;
                    resolve(blob as File);
                }
            };
            reader.readAsArrayBuffer(cordovaFile);
        });
    }
}
