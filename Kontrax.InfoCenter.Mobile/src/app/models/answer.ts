export class AnswerGetModel implements AnswerPostModel {
    identifier: string;
    answer: string;
    modifier: string;
    question: string;
}

export class AnswerPostModel {
    question: string;
    answer: string;
    modifier: string;

    constructor() {
        this.question = '';
        this.answer = '';
        this.modifier = '';
    }
}