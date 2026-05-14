import { Injectable } from '@angular/core';
import notify from 'devextreme/ui/notify';
import { eNotificationType } from 'app/core/utilities/notification.helper';
import { TranslocoService } from '@jsverse/transloco';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  [x: string]: any;
  showNotification(arg0: any) {
      throw new Error('Method not implemented.');
  }
  constructor(private translocoService: TranslocoService) {}

  showNotificationBySuccessCode(messages: string, displayTime: number = 3500) {
    const position = 'top center';
    const direction = 'down-push';
    let notificationType: string = 'success';

    // Lấy message từ file i18n
    const message =
      this.translocoService.translate(messages) ||
      'Thành công';
    notify(
      {
        message,
        height: 45,
        width: 450,
        minWidth: 150,
        type: notificationType,
        displayTime: displayTime,
        animation: {
          show: {
            type: 'fade',
            duration: 400,
            from: 0,
            to: 1,
          },
          hide: { type: 'fade', duration: 40, to: 0 },
        },
      },
      { position, direction },
    );
  }

  showNotificationByErrorCode(errorCode: string, type: eNotificationType, displayTime: number = 3500) {
    const position = 'top center';
    const direction = 'down-push';
    let notificationType: string = 'info';
    switch (type) {
      case eNotificationType.ERROR:
        notificationType = 'error';
        break;
      case eNotificationType.INFO:
        notificationType = 'info';
        break;
      case eNotificationType.SUCCESS:
        notificationType = 'success';
        break;
      case eNotificationType.WARNING:
        notificationType = 'warning';
        break;
    }
    // Lấy message từ file i18n
    const message =
      this.translocoService.translate('error-messages.' + errorCode) ||
      this.translocoService.translate('error-messages.UNKNOWN') ||
      'Đã xảy ra lỗi không xác định';
    notify(
      {
        message,
        height: 45,
        width: 450,
        minWidth: 150,
        type: notificationType,
        displayTime: displayTime,
        animation: {
          show: {
            type: 'fade',
            duration: 400,
            from: 0,
            to: 1,
          },
          hide: { type: 'fade', duration: 40, to: 0 },
        },
      },
      { position, direction },
    );
  }
}
