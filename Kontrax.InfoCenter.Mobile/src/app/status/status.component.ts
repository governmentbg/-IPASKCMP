import { Component, Input, OnInit } from '@angular/core';

@Component({
    selector: 'signal-status',
    templateUrl: './status.component.html',
    styleUrls: ['./status.component.scss']
})
export class StatusComponent implements OnInit {
    @Input() statusName: string;
    @Input() statusId: number;
    @Input() statusColor: string;

    constructor() {
    }

    ngOnInit() {
        switch (this.statusId) { // TODO: Enums
            case 2:
                this.statusColor = 'medium';
                break;
            case 4:
                this.statusColor = 'dark';
                break;
            case 5:
                this.statusColor = 'danger';
                break;
            case 6:
                this.statusColor = 'tertiary';
                break;
            case 7:
                this.statusColor = 'warning';
                break;
            case 8:
                this.statusColor = 'success';
                break;
            default:
                this.statusColor = 'light';
                break;
        }
    }

}
