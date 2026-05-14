import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, Input, OnDestroy, OnInit, ViewChild, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { SharedModule } from "app/shared/shared.module";
import { TranslocoService } from "@jsverse/transloco";
import { Subject, combineLatest, distinctUntilChanged, filter, finalize, firstValueFrom, takeUntil } from "rxjs";
import { ButtonOptionService } from "app/core/services/button-option/button-option.service";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { AccountSystemService } from "../services/account-system.service";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { NotificationService } from "app/core/services/notification/notification.service";
import { DxFormComponent } from "devextreme-angular";

@Component({
    selector: "account-popup",
    templateUrl: "./account-popup.component.html",
    styleUrls: ["./account-popup.component.scss"],
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule],
})
export class AccountPopupComponent implements OnInit, AfterViewInit, OnDestroy {
    @Input() accountSelected!: AccountInfo;
    @Input() accounts: AccountInfo[] = [];

    @ViewChild("accountForm", { static: false }) accountForm!: DxFormComponent;

    public visibilityFlag: boolean = false;
    public loadingVisible: boolean = false;

    //Data grid
    public accountGroups: AccountGroupInfo[] = [];
    public pageIndex: number = 0;
    public pageSize: number = 5;
    public maxDateOfBirth: Date = this.getCurrentDateEndOfDay();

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
    public genderOptions = [{ Name: "Male" }, { Name: "Female" }, { Name: "Other" }];

    public genderDisplayExpr = (item: any) => {
        if (!item) return "";
        return this._translocoService.translate(`account-system.gender-${item.Name.toLowerCase()}`);
    };

    public isFormValid: boolean = false;
    public accountGroupError: boolean = false;

    //Email Validation
    public gmailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/i;
    public phonePattern = /^\d{9,11}$/;

    // Keycloak Username Validation: chỉ cho phép chữ cái, số, dấu chấm, gạch dưới, gạch ngang, @
    public keycloakUsernamePattern = /^[a-zA-Z0-9._@\-]+$/;

    //Phone Validation
    // Quốc gia (US mặc định)
    public countries = [{ code: "US" }, { code: "VN" }];
    public selectedCountry: "US" | "VN" = "US";
    public isValidPhone = true;

    // state bật/tắt hiển thị
    public isPasswordVisible = false;
    public isConfirmPasswordVisible = false;

    public closeButtonOptions!: Record<string, unknown>;
    public saveButtonOptions!: Record<string, unknown>;
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonOptionService: ButtonOptionService,
        private _accountService: AccountService,
        private _accountSystemService: AccountSystemService,
        private _accountGroupService: AccountGroupService,
        private _notificationService: NotificationService,
    ) {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------
    /**
     * On init
     */
    ngOnInit(): void {
        this._accountSystemService.accountPopupVisibilityEvent$.pipe(filter((v) => v != null)).subscribe((visibility) => {
            this.visibilityFlag = visibility;
            this._changeDetectorRef.detectChanges();
        });

        this._accountSystemService.getDisplayAccountEvent$.pipe(filter((v) => v != null)).subscribe((account) => {
            this.accountSelected = account;
            this._changeDetectorRef.detectChanges();
        });

        //Get datasource product group
        this._accountGroupService.accountGroups$.subscribe((accountGroups) => {
            this.accountGroups = accountGroups.filter((x) => x.Archive != true);
            this.accountGroups.forEach((ag) => {
                ag.getExtras();
            });
            this._changeDetectorRef.detectChanges();
        });

        //button options
        this.saveButtonOptions = this._buttonOptionService.createSaveButton(() => {
            this.saveAccount();
        });

        this.closeButtonOptions = this._buttonOptionService.createCloseButton(() => {
            this._accountSystemService.setAccountPopupVisibility(false);
            this._accountSystemService.cancelUpdateAccount(this.accountSelected);
            this._changeDetectorRef.detectChanges();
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
    public accountPopup_hidden(_e: unknown) {
        this._accountSystemService.setAccountPopupVisibility(false);
    }

    // Data grid config
    getAccountGroupNumber(rowIndex: number): number {
        return this.pageIndex * this.pageSize + rowIndex + 1;
        //đánh số thứ tự bảng
    }

    handleOptionChanged(e: any): void {
        if (e.fullName == "paging.pageIndex") {
            this.pageIndex = e.value;
        }
        if (e.fullName == "paging.pageSize") {
            this.pageSize = e.value;
        }
    }

    onSelectionChanged(data: any) {
        if (data.selectedRowKeys.length > 1) {
            // Chỉ giữ lại hàng cuối cùng được chọn, bỏ các hàng trước đó
            this.accountSelected.AccountGroups = [data.selectedRowKeys.pop()];
        } else {
            this.accountSelected.AccountGroups = data.selectedRowKeys;
        }

        this.accountGroupError = !this.accountSelected.AccountGroups || this.accountSelected.AccountGroups.length === 0;

        // Cập nhật lại UI
        this._changeDetectorRef.markForCheck();
    }

    resetPasswordFields = () => {
        this.isPasswordVisible = false;
        this.isConfirmPasswordVisible = false;

        const pass = this.accountForm?.instance?.getEditor("Password");
        if (pass) {
            pass.option("mode", "password");
            pass.option("buttons[0].options.icon", "eyeopen");
        }

        const confirm = this.accountForm?.instance?.getEditor("ConfirmPassword");
        if (confirm) {
            confirm.option("mode", "password");
            confirm.option("buttons[0].options.icon", "eyeopen");
        }
    };

    onPasswordChange = () => {
        // Khi Password thay đổi, trigger re-validate ConfirmPassword bằng cách update lại field
        const confirmEditor = this.accountForm?.instance?.getEditor("ConfirmPassword");
        if (confirmEditor) {
            // Trigger re-validation bằng cách set lại value
            const currentValue = confirmEditor.option("value");
            confirmEditor.option("value", currentValue);
        }
    };

    togglePassword = () => {
        this.isPasswordVisible = !this.isPasswordVisible;

        const editor = this.accountForm?.instance?.getEditor("Password");
        if (!editor) return;

        editor.option("mode", this.isPasswordVisible ? "text" : "password");
        editor.option("buttons[0].options.icon", this.isPasswordVisible ? "eyeclose" : "eyeopen");
    };

    toggleConfirmPassword = () => {
        this.isConfirmPasswordVisible = !this.isConfirmPasswordVisible;

        const editor = this.accountForm?.instance?.getEditor("ConfirmPassword");
        if (!editor) return;

        editor.option("mode", this.isConfirmPasswordVisible ? "text" : "password");
        editor.option("buttons[0].options.icon", this.isConfirmPasswordVisible ? "eyeclose" : "eyeopen");
    };

    validateDateOfBirth = (e: any): boolean => {
        if (!e?.value) {
            return true;
        }

        const selectedDate = new Date(e.value);
        return selectedDate <= this.maxDateOfBirth;
    };

    validatePasswordMatch = (e: any): boolean => {
        // Không validate nếu ConfirmPassword trống - để required rule xử lý
        if (!e?.value) {
            return true;
        }
        // Lấy value của Password field từ form editor
        const passwordEditor = this.accountForm?.instance?.getEditor('Password');
        const passwordValue = passwordEditor?.option('value');
        // Return true chỉ khi 2 password trùng khớp
        return passwordValue === e.value;
    };

    private getCurrentDateEndOfDay(): Date {
        const now = new Date();
        now.setHours(23, 59, 59, 999);
        return now;
    }

    async saveAccount() {
        //Validation
        this.accountGroupError = !this.accountSelected.AccountGroups || this.accountSelected.AccountGroups.length === 0;
        this.isFormValid = this.accountForm.instance.validate().isValid ?? false;
        if (this.accountGroupError || !this.isFormValid) {
            var message = this._translocoService.translate("account-system.popup-account-validation-add");
            NotificationHelper.showNotification(message, eNotificationType.WARNING);
            return;
        }

        // Check password match - Kiểm tra xác thực mật khẩu
        if (this.accountSelected.IsChangePassword && this.accountSelected.Password !== this.accountSelected.ConfirmPassword) {
            var message = this._translocoService.translate("account-system.password-match");
            NotificationHelper.showNotification(message, eNotificationType.ERROR);
            return;
        }

        //Check duplicate
        var checkAccountCodeExisting = this.accounts.find((x) => x.Username.toLocaleLowerCase() == this.accountSelected.Username.toLocaleLowerCase() && x.AccountInfoId != this.accountSelected.AccountInfoId);
        if (checkAccountCodeExisting) {
            var message = this._translocoService.translate("account-system.popup-account-validation-duplicate");
            NotificationHelper.showNotification(message, eNotificationType.ERROR);
            return;
        }

        //Cập nhật cho extras
        this.accountSelected.setExtras();
        this.accountSelected.populateValuesFromGroup();

        // Gán OrganizationInfoId từ account group đã chọn
        if (this.accountSelected.AccountGroups?.length > 0) {
            const selectedGroup = this.accountGroups.find((g) => g.AccountGroupInfoId === this.accountSelected.AccountGroups[0]);
            if (selectedGroup) {
                this.accountSelected.OrganizationInfoId = selectedGroup.OrganizationInfoId;
            }
        }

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
                        this._accountSystemService.updateAccount(modifiedAccount);
                        this._accountSystemService.setAccountPopupVisibility(false);
                        this._changeDetectorRef.detectChanges();
                    }
                },
            });
    }
}
