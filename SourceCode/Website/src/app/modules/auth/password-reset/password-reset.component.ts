import { ChangeDetectorRef, Component, OnDestroy, OnInit } from "@angular/core";
import { Router, RouterLink } from "@angular/router";
import { Subject, takeUntil } from "rxjs";

import { NgIf } from "@angular/common";
import { fuseAnimations } from "@fuse/animations";
import { FuseAlertComponent, FuseAlertType } from "@fuse/components/alert";
import { SharedModule } from "app/shared/shared.module";
import { PasswordResetService } from "../../../core/services/account-management/individual/password-reset.service";
import { SystemInfo } from "app/core/domains/system-management/information/system-info-model";
import { SystemInfoService } from "app/core/services/system-management/information/system-info.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { eSystemInformationKey } from "app/core/enums/system-information-key.enum";
import { Title } from "@angular/platform-browser";
import { LanguagesComponent } from "app/layout/common/languages/languages.component";

export enum PasswordResetStep {
    EnterEmail = 1,
    EnterCode = 2,
    EnterNewPassword = 3,
    Success = 4,
}

@Component({
    selector: "auth-password-reset",
    templateUrl: "./password-reset.component.html",
    styleUrls: ["./password-reset.component.scss"],
    animations: fuseAnimations,
    standalone: true,
    imports: [RouterLink, LanguagesComponent, NgIf, SharedModule, FuseAlertComponent],
})
export class PasswordResetComponent implements OnInit, OnDestroy {
    // Step management
    currentStep: PasswordResetStep = PasswordResetStep.EnterEmail;
    PasswordResetStep = PasswordResetStep;

    // Form data
    email: string = "";
    verificationCode: string = "";
    newPassword: string = "";
    confirmPassword: string = "";

    // UI state
    loading: boolean = false;
    showAlert: boolean = false;
    alert: { type: FuseAlertType; message: string } = {
        type: "success",
        message: "",
    };

    // Password visibility
    passwordMode: "password" | "text" = "password";
    confirmPasswordMode: "password" | "text" = "password";

    // System info
    systemInfo: SystemInfo = new SystemInfo();
    eSystemInformationKey = eSystemInformationKey;
    logoUrl: string = "";
    favIcon: HTMLLinkElement = document.querySelector("#favIcon");
    logoDefault: HTMLImageElement = document.querySelector("#splashScreenIcon");

    private _unsubscribeAll: Subject<any> = new Subject<any>();

    constructor(
        private _passwordResetService: PasswordResetService,
        private _systemInfoService: SystemInfoService,
        private _storageService: AppStorageService,
        private _titleService: Title,
        private _router: Router,
        private _changeDetectorRef: ChangeDetectorRef,
    ) {}

    ngOnInit(): void {
        this._systemInfoService.systemInfo$.pipe(takeUntil(this._unsubscribeAll)).subscribe((systemInfo) => {
            this.systemInfo = systemInfo;
            if (this.favIcon) {
                this.favIcon.href = systemInfo.getInfoValueByKey(eSystemInformationKey.Favicon);
            }
            if (this.logoDefault) {
                this.logoDefault.src = systemInfo.getInfoValueByKey(eSystemInformationKey.Logo);
            }
            this._titleService.setTitle(systemInfo.getInfoValueByKey(eSystemInformationKey.Title));
            this._storageService.logoDefault = systemInfo.getInfoValueByKey(eSystemInformationKey.Logo);
            this.logoUrl = this._storageService.logoDefault;
            this._changeDetectorRef.markForCheck();
        });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Step 1: Send verification code
    // -----------------------------------------------------------------------------------------------------

    sendVerificationCode(): void {
        if (!this.email || !this.email.trim()) {
            this.showAlertMessage("error", "email-is-required");
            return;
        }

        // Simple email validation
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailRegex.test(this.email)) {
            this.showAlertMessage("error", "invalid-email-format");
            return;
        }

        this.loading = true;
        this.showAlert = false;

        this._passwordResetService
            .sendForgotPasswordCode(this.email)
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe({
                next: (response) => {
                    this.loading = false;
                    if (response.Metadata.Code === "GEN-0") {
                        this.currentStep = PasswordResetStep.EnterCode;
                        this.showAlertMessage("success", "verification-code-sent");
                    } else {
                        this.showAlertMessage("error", response.Metadata.Message || "failed-to-send-code");
                    }
                    this._changeDetectorRef.markForCheck();
                },
                error: (error) => {
                    this.loading = false;
                    this.showAlertMessage("error", "failed-to-send-code");
                    this._changeDetectorRef.markForCheck();
                },
            });
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Step 2: Verify code
    // -----------------------------------------------------------------------------------------------------

    verifyCode(): void {
        if (!this.verificationCode || this.verificationCode.length !== 5) {
            this.showAlertMessage("error", "verification-code-must-be-5-digits");
            return;
        }

        this.currentStep = PasswordResetStep.EnterNewPassword;
        this.showAlert = false;
        this._changeDetectorRef.markForCheck();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Step 3: Reset password
    // -----------------------------------------------------------------------------------------------------

    resetPassword(): void {
        if (!this.newPassword || !this.newPassword.trim()) {
            this.showAlertMessage("error", "new-password-is-required");
            return;
        }

        if (this.newPassword.length < 8) {
            this.showAlertMessage("error", "password-must-be-at-least-8-characters");
            return;
        }

        if (this.newPassword !== this.confirmPassword) {
            this.showAlertMessage("error", "passwords-do-not-match");
            return;
        }

        this.loading = true;
        this.showAlert = false;

        this._passwordResetService
            .resetPassword(this.email, this.verificationCode, this.newPassword)
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe({
                next: (response) => {
                    this.loading = false;
                    if (response.Metadata.Code === "GEN-0") {
                        this.currentStep = PasswordResetStep.Success;
                        this.showAlertMessage("success", "password-reset-successfully");
                    } else {
                        // Handle specific error codes
                        if (response.Metadata.Code === "ACC-14") {
                            this.showAlertMessage("error", "invalid-or-expired-verification-code");
                            this.currentStep = PasswordResetStep.EnterCode;
                            this.verificationCode = "";
                        } else {
                            this.showAlertMessage("error", response.Metadata.Message || "failed-to-reset-password");
                        }
                    }
                    this._changeDetectorRef.markForCheck();
                },
                error: (error) => {
                    this.loading = false;
                    this.showAlertMessage("error", "failed-to-reset-password");
                    this._changeDetectorRef.markForCheck();
                },
            });
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Navigation
    // -----------------------------------------------------------------------------------------------------

    goToSignIn(): void {
        this._router.navigate(["/sign-in"]);
    }

    goBack(): void {
        if (this.currentStep === PasswordResetStep.EnterCode) {
            this.currentStep = PasswordResetStep.EnterEmail;
            this.verificationCode = "";
        } else if (this.currentStep === PasswordResetStep.EnterNewPassword) {
            this.currentStep = PasswordResetStep.EnterCode;
            this.newPassword = "";
            this.confirmPassword = "";
        }
        this.showAlert = false;
        this._changeDetectorRef.markForCheck();
    }

    resendCode(): void {
        this.sendVerificationCode();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Password visibility toggle
    // -----------------------------------------------------------------------------------------------------

    togglePassword = (): void => {
        this.passwordMode = this.passwordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    toggleConfirmPassword = (): void => {
        this.confirmPasswordMode = this.confirmPasswordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    // -----------------------------------------------------------------------------------------------------
    // @ Value change handlers
    // -----------------------------------------------------------------------------------------------------

    onEmailChanged = (e: any): void => {
        this.email = e.value;
    };

    onCodeChanged = (e: any): void => {
        this.verificationCode = e.value;
    };

    onNewPasswordChanged = (e: any): void => {
        this.newPassword = e.value;
    };

    onConfirmPasswordChanged = (e: any): void => {
        this.confirmPassword = e.value;
    };

    // -----------------------------------------------------------------------------------------------------
    // @ Helper methods
    // -----------------------------------------------------------------------------------------------------

    private showAlertMessage(type: FuseAlertType, message: string): void {
        this.alert = { type, message };
        this.showAlert = true;
    }

    get canSubmitEmail(): boolean {
        return !!this.email && this.email.trim().length > 0;
    }

    get canSubmitCode(): boolean {
        return !!this.verificationCode && this.verificationCode.length === 5;
    }

    get canSubmitPassword(): boolean {
        return !!this.newPassword && this.newPassword.length >= 8 && this.newPassword === this.confirmPassword;
    }

    // Validation rules for confirm password (cannot use function in template binding)
    get confirmPasswordValidationRules(): any[] {
        return [
            { type: 'required', message: 'confirm-password-is-required' }
        ];
    }

    get newPasswordValidationRules(): any[] {
        return [
            { type: 'required', message: 'new-password-is-required' },
            { type: 'stringLength', min: 8, message: 'password-must-be-at-least-8-characters' }
        ];
    }
}
