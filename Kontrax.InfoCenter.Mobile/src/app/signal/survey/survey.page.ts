import { Component, OnInit } from '@angular/core';
import { SignalDataService } from '../../services/singal/signal-data.service';
import { NavController } from '@ionic/angular';
import { Survey } from '../../models/survey';
import { AnswerGetModel } from '../../models/answer';

@Component({
    selector: 'app-survey',
    templateUrl: './survey.page.html',
    styleUrls: ['./survey.page.scss'],
})
export class SurveyPage implements OnInit {
    questions: any;
    currentQuestion: any;
    nextQuestion: any;
    survey: Survey = new Survey();
    answer: AnswerGetModel = new AnswerGetModel();
    requiredError: boolean = false;
    comboValue: any;
    isFinalized: boolean = false;

    constructor(private signalDataService: SignalDataService,
                private nav: NavController) {
    }

    ngOnInit() {
        this.questions = JSON.parse(this.signalDataService.surveyData);
        this.currentQuestion = this.questions[0];
    }

    comboChanged(event) {
        const index = event.target.value;
        const currentAnswer = this.currentQuestion.answers[index];
        if (currentAnswer) {
            this.answer = <AnswerGetModel>{
                answer: currentAnswer.captionbg,
                identifier: currentAnswer.identifier,
                modifier: currentAnswer.modifier
            };
            this.setIdentifier(currentAnswer.identifier);
            const nextQuestionGuid = currentAnswer.nextQuestion;
            if (this.answer.answer.trim() !== '') {
                this.requiredError = false;
            }

            this.nextQuestion = this.questions.find(obj => {
                return obj.guid == nextQuestionGuid;
            });
        }
    }

    textboxChanged(event) {
        const currentAnswer = this.currentQuestion.answers[0]; //event.target.value;
        this.answer = <AnswerGetModel>{
            answer: event.target.value,
            identifier: currentAnswer.identifier,
            modifier: currentAnswer.modifier
        };
        if (this.answer.answer.trim() !== '') {
            this.requiredError = false;
        }
        this.setIdentifier(this.currentQuestion.answers[0].identifier);
        const nextQuestionGuid = this.currentQuestion.answers[0].nextQuestion;

        this.nextQuestion = this.questions.find(obj => {
            return obj.guid == nextQuestionGuid;
        });
    }

    radionChanged(event) {
        const index = event.target.value;
        const nextQuestionGuid = this.currentQuestion.answers[index].nextQuestion;
        const currentAnswer = this.currentQuestion.answers[index];
        this.answer = <AnswerGetModel>{
            answer: currentAnswer.captionbg,
            identifier: currentAnswer.identifier,
            modifier: currentAnswer.modifier
        };
        this.setIdentifier(currentAnswer.identifier);
        if (this.answer.answer.trim() !== '') {
            this.requiredError = false;
        }

        this.nextQuestion = this.questions.find(obj => {
            return obj.guid == nextQuestionGuid;
        });
    }

    buttonClicked(answer) {
        this.setIdentifier(answer.identifier);
        this.answer = <AnswerGetModel>{
            answer: answer.captionbg,
            identifier: answer.identifier,
            modifier: answer.modifier
        };
        this.nextQuestion = this.questions.find(obj => {
            return obj.guid == answer.nextQuestion;
        });

        this.goForward();
    }

    checkBoxChanged(event, answer) {
        answer.isSelected = event.target.checked;
    }

    goForward(): void {
        if (this.currentQuestion.type == 'checkbox') {
            this.setCheckboxAnswer();
        } else if (this.currentQuestion.type == 'textbox') {
            // TODO: Clean the textbox value
        }

        if (this.hasRequiredError()) {
            this.requiredError = true;
           return;
        } else {
            this.requiredError = false;
        }

        this.survey.answers.push({
            question: this.currentQuestion.captionbg,
            answer: this.answer.answer,
            modifier: this.answer.modifier === undefined ? '' : this.answer.modifier
        });

        if (this.nextQuestion.isFinal) {
            this.signalDataService.surveyDataJson = JSON.stringify(this.survey);
            this.nav.navigateForward('signal/location').then(() => 
                this.isFinalized = true
            );
        } else {
            this.comboValue = null;
            this.currentQuestion = this.nextQuestion;
            this.nextQuestion = {};
            this.answer = new AnswerGetModel();
        }
    }

    private setIdentifier(identifier: string) {
        if (identifier && identifier.trim() !== ''
            ) {
            if (this.survey.identifier === '') {
                this.survey.identifier += identifier;
            } else {
                this.survey.identifier += `.${identifier}`;
            }
        }
        console.log("Идентификатор:" + this.survey.identifier);
    }

    private setCheckboxAnswer(): void {
        this.answer.answer = '';
        let setPipe = false;
        for (let i = 0; i < this.currentQuestion.answers.length; i++) {
            const currentAnswer = this.currentQuestion.answers[i];
            if (currentAnswer.nextQuestion) {
                this.nextQuestion = this.questions.find(obj => {
                    return obj.guid == currentAnswer.nextQuestion;
                });
            }
            if (currentAnswer.isSelected) {
                if (setPipe) {
                    this.answer.answer += '|';
                }
                this.answer.answer += currentAnswer.captionbg;
                this.setIdentifier(currentAnswer.identifier);
                setPipe = true;
            }
        }

        if (this.answer.answer.trim() !== '') {
            this.requiredError = false;
        }
    }

    private hasRequiredError(): boolean {
        if (this.answer === undefined || this.answer.answer === undefined || this.answer.answer.trim() === '') {
            return true;
        } else {
            return false;
        }
    }
}
