import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { SharedModule } from "app/shared/shared.module";
import { TranslocoService } from "@jsverse/transloco";
import { Subject, finalize, takeUntil } from "rxjs";
import { ButtonOptionService } from "app/core/services/button-option/button-option.service";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { NotificationService } from "app/core/services/notification/notification.service";
import { DxFormComponent } from "devextreme-angular";
import { DxTabPanelTypes } from "devextreme-angular/ui/tab-panel";
import { ActivatedRoute } from "@angular/router";
import { PasswordResetService } from "app/core/services/account-management/individual/password-reset.service";
import { AppStorageService } from "app/core/app-storage/app.storage";

@Component({
    selector: "update-profile",
    templateUrl: "./update-profile.component.html",
    styleUrls: ["./update-profile.component.scss"],
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule],
})
export class UpdateProfileComponent implements OnInit, AfterViewInit, OnDestroy {
    @ViewChild("accountForm", { static: false }) accountForm!: DxFormComponent;
    @ViewChild("passwordForm", { static: false }) passwordForm!: DxFormComponent;

    public accountSelected: AccountInfo = new AccountInfo();
    public accountTemp: AccountInfo = new AccountInfo();
    public loadingVisible: boolean = false;
    public isTabPanelRendered: boolean = true;

    //Config panels
    public tabPanels: any[] = [];
    public tabsPosition: DxTabPanelTypes.Position = "top";
    public stylingMode: DxTabPanelTypes.TabsStyle = "secondary";
    public currentTab: number = 1;

    // Change password form data
    public changePasswordData = {
        currentPassword: "",
        newPassword: "",
        confirmPassword: "",
    };
    public passwordMode: "password" | "text" = "password";
    public newPasswordMode: "password" | "text" = "password";
    public confirmPasswordMode: "password" | "text" = "password";

    //Form options
    public labelMode: string = "outside";
    public labelLocation: string = "left";
    public buttonColSpan = 1;
    public colCountByScreen = {
        md: 2,
        sm: 2,
    };
    screen = (width: number) => (width < 720 ? "sm" : "md");

    //Config
    public genderOptions: any[] = [];

    public isFormValid: boolean = false;

    //Email Validation
    public gmailPattern = /^[a-zA-Z0-9._%+-]+@gmail\.com$/i;
    public phonePattern = /^\d{9,11}$/;

    public saveButtonOptions: Record<string, unknown>;
    public cancelButtonOptions: Record<string, unknown>;
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonOptionService: ButtonOptionService,
        private _accountService: AccountService,
        private _notificationService: NotificationService,
        private _activatedRoute: ActivatedRoute,
        private _passwordResetService: PasswordResetService,
        private _storageService: AppStorageService,
    ) {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------
    /**
     * On init
     */
    ngOnInit(): void {
        // Get account login from resolver AND from account$ observable to ensure we have all relationships
        this._activatedRoute.data.subscribe(({ accountLogin }) => {
            if (accountLogin) {
                // Tạo bản sao sâu của account để có thể restore nếu cần
                this.accountTemp = accountLogin.shallowCopy();
                this.accountSelected = accountLogin;
                this.accountSelected.getExtras();
                this._changeDetectorRef.detectChanges();
            }
        });

        // Subscribe to account$ để lấy dữ liệu đầy đủ từ BehaviorSubject nếu resolver thiếu
        this._accountService.account$.pipe(takeUntil(this._unsubscribeAll)).subscribe((account) => {
            if (account && account.AccountInfoId) {
                // Nếu resolver không có relationships nhưng observable có, cập nhật lại
                if (this.accountSelected.AccountRelationships.length === 0 && account.AccountRelationships.length > 0) {
                    this.accountSelected.AccountRelationships = account.AccountRelationships;
                    this.accountTemp = this.accountSelected.shallowCopy();
                    this._changeDetectorRef.detectChanges();
                }
            }
        });

        // Setup tab panels
        this.tabPanels = [
            {
                title: this._translocoService.translate("account-system.profile-info-tab"),
                tabId: 1,
                icon: "user",
            },
            {
                title: this._translocoService.translate("account-system.change-password-tab"),
                tabId: 2,
                icon: "key",
            },
        ];

        this.genderOptions = [
            { Name: this._translocoService.translate("account-system.gender-male") },
            { Name: this._translocoService.translate("account-system.gender-female") },
            { Name: this._translocoService.translate("account-system.gender-other") }
        ];

        // Update tab titles on language change (force re-render)
        this._translocoService.langChanges$.pipe(takeUntil(this._unsubscribeAll)).subscribe(() => {
            this.isTabPanelRendered = false;
            this._changeDetectorRef.detectChanges();
            setTimeout(() => {
                this.tabPanels = [
                    {
                        title: this._translocoService.translate("account-system.profile-info-tab"),
                        tabId: 1,
                        icon: "user",
                    },
                    {
                        title: this._translocoService.translate("account-system.change-password-tab"),
                        tabId: 2,
                        icon: "key",
                    },
                ];

                this.genderOptions = [
                    { Name: this._translocoService.translate("account-system.gender-male") },
                    { Name: this._translocoService.translate("account-system.gender-female") },
                    { Name: this._translocoService.translate("account-system.gender-other") }
                ];
                
                this.isTabPanelRendered = true;
                this._changeDetectorRef.detectChanges();
            });
        });

        //button options
        this.saveButtonOptions = this._buttonOptionService.createSaveButton(() => {
            this.saveAccount();
        });

        this.cancelButtonOptions = this._buttonOptionService.createCloseButton(() => {
            this.cancelChanges();
        });
    }

    ngAfterViewInit(): void {}

    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    //Tab
    handleTabPanelsChanged(e: any): void {
        if (e.addedItems.length > 0) {
            this.currentTab = e.addedItems[0].tabId;
            this._changeDetectorRef.detectChanges();
        }
    }

    cancelChanges() {
        // Restore lại dữ liệu ban đầu
        this.accountSelected.copyData(this.accountTemp);
        this.accountSelected.getExtras();
        this._changeDetectorRef.detectChanges();
        NotificationHelper.showNotification(this._translocoService.translate("account-system.notification-cancel-changes"), eNotificationType.INFO);
    }

    async saveAccount() {
        //Validation
        this.isFormValid = this.accountForm.instance.validate().isValid;
        if (!this.isFormValid) {
            var message = this._translocoService.translate("account-system.popup-account-validation-add");
            NotificationHelper.showNotification(message, eNotificationType.WARNING);
            return;
        }

        //Cập nhật cho extras
        this.accountSelected.setExtras();

        // KHÔNG gọi populateValuesFromGroup() vì chúng ta không cho phép thay đổi AccountGroups trong update profile
        // Chỉ update thông tin cá nhân, không update relationships
        // this.accountSelected.populateValuesFromGroup();

        //set loading
        this.loadingVisible = true;
        this._changeDetectorRef.detectChanges();

        //Call Api
        this._accountService
            .addAndUpdateAccount(this.accountSelected)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.loadingVisible = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: (modifiedAccount) => {
                    if (modifiedAccount) {
                        this._notificationService.showNotificationBySuccessCode("account-system.notification-save-successfully");
                        // Cập nhật lại accountTemp sau khi save thành công
                        this.accountTemp = modifiedAccount.shallowCopy();
                        this.accountSelected = modifiedAccount;
                        this.accountSelected.getExtras();
                        this._changeDetectorRef.detectChanges();
                    }
                },
                error: (error) => {
                    // Nếu có lỗi, restore lại dữ liệu cũ
                    this.accountSelected.copyData(this.accountTemp);
                    this._changeDetectorRef.detectChanges();
                },
            });
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Change Password methods
    // -----------------------------------------------------------------------------------------------------

    // onTabChange không còn cần thiết vì đã sử dụng two-way binding [(selectedIndex)]

    toggleCurrentPassword = (): void => {
        this.passwordMode = this.passwordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    toggleNewPassword = (): void => {
        this.newPasswordMode = this.newPasswordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    toggleConfirmPassword = (): void => {
        this.confirmPasswordMode = this.confirmPasswordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    onCurrentPasswordChanged = (e: any): void => {
        this.changePasswordData.currentPassword = e.value;
    };

    onNewPasswordChanged = (e: any): void => {
        this.changePasswordData.newPassword = e.value;
    };

    onConfirmPasswordChanged = (e: any): void => {
        this.changePasswordData.confirmPassword = e.value;
    };

    changePassword() {
        // Validate form
        if (this.passwordForm) {
            const result = this.passwordForm.instance.validate();
            if (!result.isValid) {
                NotificationHelper.showNotification(this._translocoService.translate("Please fill in all required fields correctly"), eNotificationType.WARNING);
                return;
            }
        }

        // Validate passwords match
        if (this.changePasswordData.newPassword !== this.changePasswordData.confirmPassword) {
            NotificationHelper.showNotification(this._translocoService.translate("New password and confirm password do not match"), eNotificationType.ERROR);
            return;
        }

        // Validate minimum length
        if (this.changePasswordData.newPassword.length < 8) {
            NotificationHelper.showNotification(this._translocoService.translate("Password must be at least 8 characters"), eNotificationType.ERROR);
            return;
        }

        // Validate max length
        if (this.changePasswordData.newPassword.length > 50) {
            NotificationHelper.showNotification(this._translocoService.translate("Password must not exceed 50 characters"), eNotificationType.ERROR);
            return;
        }

        // Validate new password is different from current password
        if (this.changePasswordData.newPassword === this.changePasswordData.currentPassword) {
            NotificationHelper.showNotification(this._translocoService.translate("New password must be different from current password"), eNotificationType.ERROR);
            return;
        }

        this.loadingVisible = true;
        this._changeDetectorRef.detectChanges();

        const accountId = this._storageService.accountInfoId;

        this._passwordResetService
            .changePassword(accountId, this.changePasswordData.currentPassword, this.changePasswordData.newPassword)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.loadingVisible = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: (response) => {
                    if (response.Metadata.Code === "GEN-0") {
                        this._notificationService.showNotificationBySuccessCode("account-system.password-changed-successfully");
                        // Reset form
                        this.changePasswordData = {
                            currentPassword: "",
                            newPassword: "",
                            confirmPassword: "",
                        };
                        this._changeDetectorRef.detectChanges();
                    } else {
                        this._notificationService.showNotificationByErrorCode(response.Metadata.Code, eNotificationType.ERROR);
                    }
                },
                error: (error) => {
                    NotificationHelper.showNotification(this._translocoService.translate("Failed to change password"), eNotificationType.ERROR);
                },
            });
    }

    resetPasswordForm(): void {
        this.changePasswordData = {
            currentPassword: "",
            newPassword: "",
            confirmPassword: "",
        };
        this._changeDetectorRef.detectChanges();
    }
}
