import { ChangeDetectionStrategy, ChangeDetectorRef, Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges, ViewChild, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { SharedModule } from "app/shared/shared.module";
import { TranslocoService } from "@jsverse/transloco";
import { Subject, filter, finalize, takeUntil } from "rxjs";
import { ButtonOptionService } from "app/core/services/button-option/button-option.service";
import { DxFormComponent } from "devextreme-angular";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { AccountGroupSystemService } from "../services/account-group-system.service";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";
import { eRole } from "app/core/enums/account-management/enum-role.enum";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { NotificationService } from "app/core/services/notification/notification.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { OrganizationService } from "app/core/services/organization-management/organization.service";

@Component({
    selector: "account-group-popup",
    templateUrl: "./account-group-popup.component.html",
    styleUrls: ["./account-group-popup.component.scss"],
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule],
})
export class AccountGroupPopupComponent implements OnInit, OnDestroy, OnChanges {
    @Input() accountGroupSelected!: AccountGroupInfo;
    @Input() accountGroups: AccountGroupInfo[] = [];

    public visibilityFlag: boolean = false;
    public loadingVisible: boolean = false;

    public isFormValid: boolean = false;
    @ViewChild("accountGroupForm", { static: false }) accountGroupForm!: DxFormComponent;

    public labelMode: string = "outside";
    public labelLocation: string = "left";
    public buttonColSpan = 1;
    public colCountByScreen = {
        md: 2,
        sm: 2,
    };
    screen = (width: number) => (width < 720 ? "sm" : "md");

    roleOptions = [
        { Id: eRole.Admin, Name: this._translocoService.translate("account-group-system.role-admin") },
        { Id: eRole.Operator, Name: this._translocoService.translate("account-group-system.role-operator") },
    ];

    public isSuperAdmin: boolean = false;
    public showOrganizationField: boolean = false;
    public organizationOptions: { Id: number; Name: string }[] = [];

    public closeButtonOptions: Record<string, unknown> = {};
    public saveButtonOptions: Record<string, unknown> = {};
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonOptionService: ButtonOptionService,
        private _accountGroupService: AccountGroupService,
        private _accountGroupSystemService: AccountGroupSystemService,
        private _notificationService: NotificationService,
        private _appStorageService: AppStorageService,
        private _organizationService: OrganizationService,
    ) {}

    ngOnInit(): void {
        this.isSuperAdmin = this._appStorageService.roleId === eRole.Admin && this._appStorageService.organizationInfoId === 0;

        if (this.isSuperAdmin) {
            this._organizationService.organizations$
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe((orgs) => {
                    this.organizationOptions = orgs.map((o) => ({ Id: o.OrganizationInfoId, Name: o.OrganizationName }));
                    this._changeDetectorRef.detectChanges();
                });
        }

        this._accountGroupSystemService.accountGroupPopupVisibilityEvent$
            .pipe(filter((v) => v != null), takeUntil(this._unsubscribeAll))
            .subscribe((visibility) => {
                this.visibilityFlag = visibility;
                this._changeDetectorRef.detectChanges();
            });

        this._accountGroupSystemService.getDisplayAccountGroupEvent$
            .pipe(filter((v) => v != null), takeUntil(this._unsubscribeAll))
            .subscribe((accountGroup) => {
                this.accountGroupSelected = accountGroup;
                this.showOrganizationField = this.isSuperAdmin &&
                    (accountGroup.AccountGroupInfoId === 0 || accountGroup.OrganizationInfoId === 0);
                this._changeDetectorRef.detectChanges();
            });

        this.saveButtonOptions = this._buttonOptionService.createSaveButton(() => {
            this.saveAccountGroup();
        });

        this.closeButtonOptions = this._buttonOptionService.createCloseButton(() => {
            this._accountGroupSystemService.cancelUpdateAccountGroup(this.accountGroupSelected);
            this._accountGroupSystemService.setAccountGroupPopupVisibility(false);
            this._changeDetectorRef.detectChanges();
        });
    }

    ngOnChanges(changes: SimpleChanges): void {}

    ngOnDestroy(): void {
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    public accountGroupPopup_hidden(_e: unknown) {
        this._accountGroupSystemService.setAccountGroupPopupVisibility(false);
        this._changeDetectorRef.detectChanges();
    }

    async saveAccountGroup() {
        if (this.accountGroupForm && this.accountGroupForm.instance) {
            const validateResult = this.accountGroupForm.instance.validate();
            this.isFormValid = validateResult.isValid === true;
            if (!this.isFormValid) {
                NotificationHelper.showNotification(this._translocoService.translate("account-group-system.popup-account-group-validation-add"), eNotificationType.WARNING);
                return;
            }
        }

        const checkAccountGroupCodeExisting = this.accountGroups.find(
            (x) => x.Code.toLocaleLowerCase() == this.accountGroupSelected.Code.toLocaleLowerCase() &&
                x.AccountGroupInfoId != this.accountGroupSelected.AccountGroupInfoId
        );

        if (checkAccountGroupCodeExisting) {
            const message = this._translocoService.translate("account-group-system.popup-account-group-validation-duplicate");
            NotificationHelper.showNotification(message, eNotificationType.ERROR);
            return;
        }

        if (!this.isSuperAdmin) {
            this.accountGroupSelected.OrganizationInfoId = this._appStorageService.organizationInfoId;
        }

        const isCreateMode = this.accountGroupSelected.AccountGroupInfoId === 0;

        this.accountGroupSelected.setExtras();

        this.loadingVisible = true;
        this._changeDetectorRef.detectChanges();

        this._accountGroupService
            .addAndUpdateAccountGroup(this.accountGroupSelected)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.loadingVisible = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: (modifiedAccountGroup) => {
                    if (!modifiedAccountGroup) return;

                    this.accountGroupSelected.AccountGroupInfoId = modifiedAccountGroup.AccountGroupInfoId;
                    this._accountGroupSystemService.updateAccountGroup(modifiedAccountGroup);
                    this._notificationService.showNotificationBySuccessCode("account-group-system.notification-save-successfully");

                    if (isCreateMode) {
                        this._accountGroupSystemService.setAccountGroupPopupVisibility(false);
                    }

                    this._changeDetectorRef.detectChanges();
                },
                error: (error) => {
                    console.error('Save account group error:', error);
                },
            });
    }
}
