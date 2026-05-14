import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { fuseAnimations } from "@fuse/animations";
import { SharedModule } from "app/shared/shared.module";
import { Subject, filter, takeUntil } from "rxjs";
import { TranslocoService } from "@jsverse/transloco";
import { confirm } from "devextreme/ui/dialog";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { ButtonActionService } from "app/core/services/button-action/button-action.service";
import { eActionButton } from "app/core/enums/action-button.enum";
import { SystemSettingService } from "app/core/services/system-management/system-setting/system-setting.service";
import { SystemSettingPopupComponent } from "../system-setting-popup/system-setting-popup.component";
import { SystemSettingSystemService } from "../service/system-setting.service";
import { SystemSetting } from "app/core/domains/system-management/system-setting/system-setting.model";

@Component({
    selector: "system-setting-list",
    templateUrl: "./system-setting-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule, SystemSettingPopupComponent],
    providers: [SystemSettingSystemService],
})
export class SystemSettingListComponent implements OnInit, OnDestroy {
    public loadingVisible: boolean = false;
    public settings: SystemSetting[] = [];
    public settingSelected: SystemSetting = undefined;
    public settingTemp: SystemSetting = undefined;
    public settingTempIndex: number = 0;
    public pageIndex: number = 0;
    public pageSize: number = 10;

    private _unsubscribeAll = new Subject<any>();

    constructor(
        private _activatedRoute: ActivatedRoute,
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonActionService: ButtonActionService,
        private _systemSettingService: SystemSettingService,
        private _systemSettingSystemService: SystemSettingSystemService,
    ) {}

    ngOnInit(): void {
        this.settings = this._activatedRoute.snapshot.data["settings"] || [];

        this._systemSettingSystemService.getUpdateSettingEvent$
            .pipe(
                filter((s) => s != null),
                takeUntil(this._unsubscribeAll),
            )
            .subscribe((setting) => {
                const index = this.settings.findIndex((s) => s.SystemSettingId === setting.SystemSettingId);
                if (index !== -1) {
                    this.settings[index] = setting;
                    this.settings = [...this.settings];
                }
                this._changeDetectorRef.detectChanges();
            });

        this._systemSettingSystemService.getCancelUpdateSettingEvent$
            .pipe(
                filter((s) => s != null),
                takeUntil(this._unsubscribeAll),
            )
            .subscribe(() => {
                const selected = this.settings[this.settingTempIndex];
                if (selected && this.settingTemp) {
                    selected.copyData(this.settingTemp);
                    this._changeDetectorRef.detectChanges();
                }
            });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(true);
        this._unsubscribeAll.complete();
    }

    // @ Grid helpers

    getRowNumber(rowIndex: number): number {
        return this.pageIndex * this.pageSize + rowIndex + 1;
    }

    handleOptionChanged(e: any): void {
        if (e.fullName === "paging.pageIndex") this.pageIndex = e.value;
        if (e.fullName === "paging.pageSize") this.pageSize = e.value;
    }

    // @ Action buttons

    getActionButtons(setting: SystemSetting): any[] {
        if (!setting) return [];
        if (setting.Archive) return this._buttonActionService.createActionButtons([eActionButton.RESTORE]);
        if (setting.Active) return this._buttonActionService.createActionButtons([eActionButton.EDIT, eActionButton.DELETE, eActionButton.INACTIVE]);
        return this._buttonActionService.createActionButtons([eActionButton.DELETE, eActionButton.ACTIVE]);
    }

    onItemClick(event: { itemData: { id: any } }, data: SystemSetting): void {
        switch (event.itemData.id) {
            case eActionButton.EDIT:
                this.editSetting(data);
                break;
            case eActionButton.DELETE:
                this.removeSetting(data);
                break;
            case eActionButton.RESTORE:
                this.restoreSetting(data);
                break;
            case eActionButton.ACTIVE:
            case eActionButton.INACTIVE:
                this.toggleStatus(data);
                break;
        }
    }

    // CRUD

    editSetting(e: SystemSetting): void {
        const selected = this.settings.find((s) => s.SystemSettingId === e.SystemSettingId);
        if (!selected) return;

        if (!selected.Active || selected.Archive) {
            NotificationHelper.showNotification(this._translocoService.translate("Cannot edit setting in this status"), eNotificationType.WARNING);
            return;
        }

        this.settingTemp = selected.shallowCopy();
        this.settingTempIndex = this.settings.indexOf(selected);
        this.settingSelected = selected;
        this._systemSettingSystemService.displaySetting(selected);
        this._systemSettingSystemService.setSettingPopupVisibility(true);
        this._changeDetectorRef.detectChanges();
    }

    removeSetting(e: SystemSetting): void {
        const selected = this.settings.find((s) => s.SystemSettingId === e.SystemSettingId);
        if (!selected) return;

        confirm(this._translocoService.translate("Do you want to delete this setting?"), this._translocoService.translate("Confirm")).then((ok: boolean) => {
            if (!ok) return;
            selected.Active = false;
            selected.Archive = true;
            this._systemSettingService
                .updateSystemSetting(selected)
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: (result) => {
                        if (result) {
                            NotificationHelper.showNotification(this._translocoService.translate("Deleted Successfully"), eNotificationType.SUCCESS);
                            const index = this.settings.findIndex((s) => s.SystemSettingId === result.SystemSettingId);
                            if (index !== -1) this.settings[index] = result;
                            this.settings = [...this.settings];
                            this._changeDetectorRef.detectChanges();
                        }
                    },
                    error: () => NotificationHelper.showNotification("Delete Failed", eNotificationType.ERROR),
                });
        });
    }

    restoreSetting(e: SystemSetting): void {
        const selected = this.settings.find((s) => s.SystemSettingId === e.SystemSettingId);
        if (!selected) return;

        confirm(this._translocoService.translate("Do you want to restore this setting?"), this._translocoService.translate("Confirm")).then((ok: boolean) => {
            if (!ok) return;
            selected.Archive = false;
            selected.Active = true;
            this._systemSettingService
                .updateSystemSetting(selected)
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: (result) => {
                        if (result) {
                            NotificationHelper.showNotification(this._translocoService.translate("Restored Successfully"), eNotificationType.SUCCESS);
                            const index = this.settings.findIndex((s) => s.SystemSettingId === result.SystemSettingId);
                            if (index !== -1) this.settings[index] = result;
                            this.settings = [...this.settings];
                            this._changeDetectorRef.detectChanges();
                        }
                    },
                    error: () => NotificationHelper.showNotification("Restore Failed", eNotificationType.ERROR),
                });
        });
    }

    toggleStatus(e: SystemSetting): void {
        const selected = this.settings.find((s) => s.SystemSettingId === e.SystemSettingId);
        if (!selected || selected.Archive) return;

        const wasActive = selected.Active;
        confirm(this._translocoService.translate(`Do you want to ${wasActive ? "deactivate" : "activate"} this setting?`), this._translocoService.translate("Confirm")).then((ok: boolean) => {
            if (!ok) return;
            selected.Active = !wasActive;
            this._systemSettingService
                .updateSystemSetting(selected)
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: (result) => {
                        if (result) {
                            NotificationHelper.showNotification(this._translocoService.translate("Status changed successfully"), eNotificationType.SUCCESS);
                            const index = this.settings.findIndex((s) => s.SystemSettingId === result.SystemSettingId);
                            if (index !== -1) this.settings[index] = result;
                            this.settings = [...this.settings];
                            this._changeDetectorRef.detectChanges();
                        } else {
                            selected.Active = wasActive;
                            this._changeDetectorRef.detectChanges();
                        }
                    },
                    error: () => {
                        selected.Active = wasActive;
                        NotificationHelper.showNotification("Status change failed", eNotificationType.ERROR);
                        this._changeDetectorRef.detectChanges();
                    },
                });
        });
    }

    // @ Display helpers

    getStatus(item: SystemSetting): string {
        if (item.Active && !item.Archive) return "Active";
        if (!item.Active && item.Archive) return "Deleted";
        return "Inactive";
    }

    getStatusStyle(item: SystemSetting): string {
        if (item.Active && !item.Archive) return "bg-green-200 text-green-800 dark:bg-green-600 dark:text-green-50";
        if (!item.Active && item.Archive) return "bg-red-200 text-red-800 dark:bg-red-600 dark:text-red-50";
        return "bg-yellow-200 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-50";
    }
}
