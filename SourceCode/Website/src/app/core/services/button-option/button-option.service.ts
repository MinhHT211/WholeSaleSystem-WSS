import { Injectable } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';

@Injectable({
    providedIn: 'root',
})
export class ButtonOptionService {
    constructor(private transloco: TranslocoService) {}

    createAddButton(onClick: () => void) {
        return {
            icon: 'add',
            type: 'default',
            stylingMode: 'contained',
            text: this.transloco.translate('add-button'),
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

    createSaveButton(onClick: () => void) {
        return {
            // icon: 'save',
            type: 'default',
            stylingMode: 'contained',
            text: this.transloco.translate('confirm-button'),
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

    createCloseButton(onClick: () => void) {
        return {
            // icon: 'close',
            type: 'danger',
            stylingMode: 'contained',
            text: this.transloco.translate('cancel-button'),
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

    createSearchButton(onClick: () => void) {
        return {
            icon: 'search',
            type: 'default',
            stylingMode: 'contained',
            text: this.transloco.translate('search-button'),
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

    createReportButton(onClick: () => void) {
        return {
            icon: 'datapie',
            type: 'default',
            stylingMode: 'contained',
            text: 'Báo cáo',
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

    createPrint(onClick: () => void) {
        return {
            icon: 'print',
            type: 'default',
            stylingMode: 'contained',
            text: this.transloco.translate('print-button'),
            onClick: onClick,
            width: 120,
            height: 40,
        };
    }

     createPreviewPriceButton(onClick: () => void) {
        return {
            // icon: "money",
            type: 'default',
            stylingMode: 'contained',
            text: this.transloco.translate('Shipment-Info.preview-price'),
            onClick: onClick,
            width: 140,
            height: 40,
        };
    }
    /* Dxi column button options */
}
