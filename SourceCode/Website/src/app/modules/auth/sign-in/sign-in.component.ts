import { AuthService } from "app/core/auth/auth.service";
import { SystemInfo } from "app/core/domains/system-management/information/system-info-model";
import { SystemInfoService } from "app/core/services/system-management/information/system-info.service";
import { SharedModule } from "app/shared/shared.module";
import { defer, Subject, takeUntil } from "rxjs";

import { NgIf } from "@angular/common";
import { AfterViewInit, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation } from "@angular/core";
import { NgForm, UntypedFormBuilder, UntypedFormGroup, Validators } from "@angular/forms";
import { Title } from "@angular/platform-browser";
import { ActivatedRoute, Router, RouterLink } from "@angular/router";
import { fuseAnimations } from "@fuse/animations";
import { FuseAlertComponent, FuseAlertType } from "@fuse/components/alert";
import { SignInManagementService } from "./services/sign-in-management.service";
import { appStorageKeys, AppStorageService } from "app/core/app-storage/app.storage";
import { ConfigService } from "app/core/configs/config.service";
import { eSystemInformationKey } from "app/core/enums/system-information-key.enum";
import { LanguagesComponent } from "app/layout/common/languages/languages.component";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { DxFormComponent } from "devextreme-angular";

@Component({
    selector: "auth-sign-in",
    styleUrls: ["./sign-in.component.scss"],
    templateUrl: "./sign-in.component.html",
    encapsulation: ViewEncapsulation.None,
    animations: fuseAnimations,
    standalone: true,
    imports: [RouterLink, LanguagesComponent, NgIf, SharedModule, FuseAlertComponent],
})
export class AuthSignInComponent implements OnInit, OnDestroy, AfterViewInit {
    @ViewChild(DxFormComponent) dxForm!: DxFormComponent;

    alert: { type: FuseAlertType; message: string } = {
        type: "success",
        message: "",
    };

    public showAlert: boolean = false;
    public systemInfo: SystemInfo = new SystemInfo();
    public eSystemInformationKey = eSystemInformationKey;
    public favIcon: HTMLLinkElement = document.querySelector("#favIcon");
    public logoDefault: HTMLImageElement = document.querySelector("#splashScreenIcon");
    public signInForm: UntypedFormGroup;
    public rememberMe: boolean = false;

    public logoUrl: string = "";

    // DevExtreme form properties
    passwordMode: "password" | "text" = "password";
    loading = false;
    canSubmit = false;

    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor(
        private _configService: ConfigService,
        private _authService: AuthService,
        private _storageService: AppStorageService,
        private _systemInfoService: SystemInfoService,
        private _titleService: Title,
        private _formBuilder: UntypedFormBuilder,
        private _router: Router,
        private _changeDetectorRef: ChangeDetectorRef,
        private _signInManagementService: SignInManagementService,
        private _accountService: AccountService,
        private _activatedRoute: ActivatedRoute,
    ) {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    /**
     * On init
     */
    ngOnInit(): void {
        // Create the form
        this.signInForm = this._formBuilder.group({
            username: ["", [Validators.required]],
            password: ["", Validators.required],
            rememberMe: [""],
        });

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

        // Auto sign in by token 
        if (this._storageService.remember) {
            this.signInByToken();
        }
    }

    /**
     * After view init
     */
    ngAfterViewInit(): void {
        this.updateCanSubmit();
    }

    /**
     * On destroy
     */
    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Sign in
     */
    signIn(): void {
        // Validate dx-form
        if (this.dxForm) {
            const res = this.dxForm.instance.validate();
            if (!res.isValid) {
                // Set the alert
                this.alert = {
                    type: "error",
                    message: "Please enter all required fields correctly",
                };
                // Show the alert
                this.showAlert = true;
                return;
            }
        }

        // Return if the form is invalid
        if (this.signInForm.invalid) {
            return;
        }

        // Disable the form
        this.signInForm.disable();
        this.loading = true;

        // Hide the alert
        this.showAlert = false;

        // Sign in
        this._authService
            .signIn(this.signInForm.value)
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe({
                next: () => {

                    this._storageService.remember = this.rememberMe;

                    // 2) (AuthService.signIn đã set accessToken/refreshToken rồi)
                    // Nhưng để chắc chắn nó persist theo remember, set lại một lần:
                    this._storageService.accessToken = this._storageService.accessToken;
                    this._storageService.refreshToken = this._storageService.refreshToken;

                    if (!this.rememberMe) {
                        // đảm bảo không để lại dữ liệu ở localStorage khi không remember
                        localStorage.removeItem(appStorageKeys.accessToken);
                        localStorage.removeItem(appStorageKeys.refreshToken);
                        localStorage.removeItem(appStorageKeys.rememberLogin);
                        localStorage.removeItem(appStorageKeys.authenticated);
                    }
                },
                error: (error) => {
                    // Re-enable the form
                    this.signInForm.enable();
                    this.loading = false;

                    // Reset the form
                    this.signInForm.reset();

                    // Set the alert
                    this.alert = {
                        type: "error",
                        message: "wrong-username-or-password",
                    };

                    // Show the alert
                    this.showAlert = true;
                },
                complete: () => {
                    // Set the redirect url.
                    // The '/signed-in-redirect' is a dummy url to catch the request and redirect the user
                    // to the correct page after a successful sign in. This way, that url can be set via
                    // routing file and we don't have to touch here.
                    const redirectURL = this._activatedRoute.snapshot.queryParamMap.get("redirectURL") || "/signed-in-redirect";

                    // Navigate to the redirect url
                    this._router.navigateByUrl(redirectURL);
                },
            });
    }

    /**
     * Toggle password visibility
     */
    togglePassword = (): void => {
        this.passwordMode = this.passwordMode === "password" ? "text" : "password";
        this._changeDetectorRef.detectChanges();
    };

    /**
     * Handle username value changed
     */
    onUsernameChanged = (e: any): void => {
        this.signInForm.patchValue({ username: e.value });
        this.updateCanSubmit();
    };

    /**
     * Handle password value changed
     */
    onPasswordChanged = (e: any): void => {
        this.signInForm.patchValue({ password: e.value });
        this.updateCanSubmit();
    };

    /**
     * Update can submit status
     */
    private updateCanSubmit(): void {
        const username = this.signInForm.get("username")?.value;
        const password = this.signInForm.get("password")?.value;
        this.canSubmit = !!username && !!password;
    }

    /**
     * Sign in by token
     */
    signInByToken(): void {
    if (!this._storageService.remember) return;

    const refreshToken = this._storageService.refreshToken;
    const accessToken = this._storageService.accessToken;

    if (!refreshToken && !accessToken) {
        // không có token để login
        this._storageService.clearStorage();
        return;
    }

    this.loading = true;

    this._authService.signInUsingToken()
        .pipe(takeUntil(this._unsubscribeAll))
        .subscribe({
        next: () => {
            const redirectURL =
            this._activatedRoute.snapshot.queryParamMap.get("redirectURL") || "/signed-in-redirect";
            this._router.navigateByUrl(redirectURL);
        },
        error: () => {
            this._storageService.clearStorage();
            this.loading = false;
        },
        complete: () => (this.loading = false),
        });
    }


}
