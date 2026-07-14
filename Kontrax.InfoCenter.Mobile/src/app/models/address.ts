export class Address {
    city: string;
    /**
     * ж.к
     */
    residentialArea: string;
    /**
     * квартал
     */
    neighborhood: string;
    street: string;
    streetNumber: string;
    blockNumber: string;
    entrance: string;
    floor: string;
    apartment: string;

    constructor() {
        this.city = '';
        this.residentialArea = '';
        this.neighborhood = '';
        this.street = '';
        this.streetNumber = '';
        this.blockNumber = '';
        this.entrance = '';
        this.floor = '';
        this.apartment = '';
    }
}