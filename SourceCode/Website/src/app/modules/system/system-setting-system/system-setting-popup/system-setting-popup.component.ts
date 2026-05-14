import { ChangeDetectionStrategy, ChangeDetectorRef, Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewEncapsulation } from "@angular/core";
import { Subject, filter, finalize, takeUntil } from "rxjs";
import { TranslocoService } from "@jsverse/transloco";
import { SharedModule } from "app/shared/shared.module";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { SystemSettingService } from "app/core/services/system-management/system-setting/system-setting.service";
import { ButtonOptionService } from "app/core/services/button-option/button-option.service";
import { SystemSettingSystemService } from "../service/system-setting.service";
import { SystemSetting } from "app/core/domains/system-management/system-setting/system-setting.model";

@Component({
    selector: "system-setting-popup",
    templateUrl: "./system-setting-popup.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone: true,
    imports: [SharedModule],
})
export class SystemSettingPopupComponent implements OnInit, OnDestroy {
    @Input() settingSelected: SystemSetting = new SystemSetting();
    @Output() settingSelectedChange = new EventEmitter<SystemSetting>();

    public isPopupVisible: boolean = false;
    public loadingVisible: boolean = false;
    public saveButtonOptions: Record<string, unknown>;
    public closeButtonOptions: Record<string, unknown>;

    public settings: SystemSetting[] = [];

    private _isClosing: boolean = false;
    private _unsubscribeAll = new Subject<any>();

    constructor(
        private _changeDetectorRef: ChangeDetectorRef,
        private _translocoService: TranslocoService,
        private _buttonOptionService: ButtonOptionService,
        private _systemSettingService: SystemSettingService,
        private _systemSettingSystemService: SystemSettingSystemService,
    ) {}

    ngOnInit(): void {
        this.saveButtonOptions = this._buttonOptionService.createSaveButton(() => this.onSave());
        this.closeButtonOptions = this._buttonOptionService.createCloseButton(() => this._close(true));

        this._systemSettingSystemService.settingPopupVisibilityEvent$.pipe(takeUntil(this._unsubscribeAll)).subscribe((flag) => {
            this.isPopupVisible = flag;
            if (flag) this._isClosing = false;
            this._changeDetectorRef.detectChanges();
        });

        this._systemSettingSystemService.getDisplaySettingEvent$
            .pipe(
                filter((s) => s != null),
                takeUntil(this._unsubscribeAll),
            )
            .subscribe((setting) => {
                this.settingSelected = setting;
                this._changeDetectorRef.detectChanges();
            });

        this._systemSettingService.settings$.pipe(takeUntil(this._unsubscribeAll)).subscribe((settings) => {
            this.settings = settings || [];
        });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(true);
        this._unsubscribeAll.complete();
    }

    private normalizeValue(value: string | undefined): string {
        return value ? value.replace(/\s+/g, "").toLowerCase() : "";
    }

    private validateDuplicate(): boolean {
        const currentKey = this.normalizeValue(this.settingSelected.ConfigKey);
        const duplicate = this.settings.find((s) => this.normalizeValue(s.ConfigKey) === currentKey && s.SystemSettingId !== this.settingSelected.SystemSettingId && !s.Archive);
        if (duplicate) {
            NotificationHelper.showNotification(this._translocoService.translate("conversion-management.Config Key duplicate"), eNotificationType.ERROR);
            return false;
        }
        return true;
    }

    onSave(): void {
        if (!this.settingSelected) return;
        if (!this.validateDuplicate()) return;

        this.loadingVisible = true;
        this._changeDetectorRef.detectChanges();

        this._systemSettingService
            .updateSystemSetting(this.settingSelected)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.loadingVisible = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: (result) => {
                    NotificationHelper.showNotification(this._translocoService.translate("Saved Successfully"), eNotificationType.SUCCESS);
                    this._systemSettingSystemService.updateSetting(result);
                    this.settingSelectedChange.emit(result);
                    this._close(false);
                },
                error: () => NotificationHelper.showNotification("Save Failed", eNotificationType.ERROR),
            });
    }

    onPopupHidden(): void {
        if (!this._isClosing) {
            this._systemSettingSystemService.cancelUpdateSetting(this.settingSelected);
            this._systemSettingSystemService.setSettingPopupVisibility(false);
        }
        this._isClosing = false;
    }

    private _close(shouldCancel: boolean): void {
        this._isClosing = true;
        if (shouldCancel) this._systemSettingSystemService.cancelUpdateSetting(this.settingSelected);
        this.isPopupVisible = false;
        this._systemSettingSystemService.setSettingPopupVisibility(false);
        this._changeDetectorRef.detectChanges();
    }
}
