import { Component, OnInit } from '@angular/core';
import { MessageService } from '../../services/message/message.service';
import { NavController } from '@ionic/angular';

@Component({
  selector: 'app-list',
  templateUrl: './list.page.html',
  styleUrls: ['./list.page.scss'],
})
export class ListPage implements OnInit {
    messages = [];
    take: number = 15;
    skip: number = 0;
    loading: boolean = false;

    constructor(private messageService: MessageService,
        private nav: NavController    ) { }

    ngOnInit(): void {
        this.loading = true;
        this.messageService.getMessages(this.take, this.skip).then(res => {
            this.messages = res;
            this.messages.forEach(element => this.severityForMessage(element));
            this.skip += this.take;
            this.take += this.take;
            this.loading = false;
        }).catch(err => {
            alert(err);
            this.loading = false;
        });
    }

    severityForMessage(element) {
            switch (element.severity) {
                case 1:
                    element.severityColor = "primary";
                    element.icon = "information-circle-outline";
                    element.severityInfo = "Информация";
                    break;
                case 2:
                    element.severityColor = "warning";
                    element.icon = "warning-outline";
                    element.severityInfo = "Предупреждение";
                    break;
                case 3:
                    element.severityColor = "danger";
                    element.icon = "alert-circle-outline";
                    element.severityInfo = "Важно";
                    break;
                case 4:
                    element.severityColor = "success";
                    element.icon = "checkmark-circle-outline";
                    element.severityInfo = "Успешно";
                    break;
            }
    }

    loadMessages(infiniteScroll): void {
        this.messageService.getMessages(this.take, this.skip).then(res => {
            for (let i = 0; i < res.length; i++) {
                this.severityForMessage(res[i]);
                this.messages.push(res[i]);
            }
            this.skip += this.take;
            this.take += this.take;
            infiniteScroll.target.complete();
        }).catch(err => {
            alert(err);
        });
    }

    goToMessage(id): void {
        this.nav.navigateForward(`/message/details/${id}`);
    }

}
