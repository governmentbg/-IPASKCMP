import { Component, OnInit } from '@angular/core';
import { MessageService } from '../../services/message/message.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-details',
  templateUrl: './details.page.html',
  styleUrls: ['./details.page.scss'],
})
export class DetailsPage implements OnInit {
    id: number;
    loading: boolean = true;
    message: any;
    severity: string;
    severityInfo: string;
    icon: string;

    constructor(private activatedRoute: ActivatedRoute,
        private messageService: MessageService) {
        this.id = this.activatedRoute.snapshot.params['id'];
    }

    ngOnInit() {
        this.messageService.getMessage(this.id).then(async message => {
            this.message = message;
            switch (message.severity) {
                case 1:
                    this.severity = "primary";
                    this.icon = "information-circle-outline";
                    this.severityInfo = "Информация";
                    break;
                case 2:
                    this.severity = "warning";
                    this.icon = "warning-outline";
                    this.severityInfo = "Предупреждение";
                    break;
                case 3:
                    this.severity = "danger";
                    this.icon = "alert-circle-outline";
                    this.severityInfo = "Важно";
                    break;
                case 4:
                    this.severity = "success";
                    this.icon = "checkmark-circle-outline";
                    this.severityInfo = "Успешно";
                    break;
            }
            this.loading = false;
        }).catch(e => {
            this.loading = false;
        });
  }

}
