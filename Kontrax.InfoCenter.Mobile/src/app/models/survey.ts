import { AnswerPostModel } from './answer';

export class Survey {
    identifier: string;
    answers: AnswerPostModel[];

    constructor() {
        this.answers = [];
        this.identifier = '';
    }
}