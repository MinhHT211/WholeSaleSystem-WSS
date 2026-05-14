import notify from "devextreme/ui/notify";

export enum eNotificationType {
    ERROR,
    INFO,
    SUCCESS,
    WARNING,
}

export class NotificationHelper {
    static create(ERROR: eNotificationType, arg1: string): any {
        throw new Error('Method not implemented.');
    }
    static showNotification(msg: string, type: eNotificationType, displayTime: number = 3500) {
        const position = "top center";
        const direction = "down-push";
        var notificationType: string = "info";
        switch (type) {
            case eNotificationType.ERROR:
                notificationType = "error";
                break;
            case eNotificationType.INFO:
                notificationType = "info";
                break;
            case eNotificationType.SUCCESS:
                notificationType = "success";
                break;
            case eNotificationType.WARNING:
                notificationType = "warning";
                break;
        }
        notify(
            {
                message: msg,
                height: 45,
                width: 450,
                minWidth: 150,
                type: notificationType,
                displayTime: displayTime,
                animation: {
                    show: {
                        type: "fade",
                        duration: 400,
                        from: 0,
                        to: 1,
                    },
                    hide: { type: "fade", duration: 40, to: 0 },
                },
            },
            { position, direction },
        );
    }
}
