import { AuthService } from "app/core/auth/auth.service";
import { finalize, Subject, takeUntil, takeWhile, tap, timer } from "rxjs";

import { I18nPluralPipe, NgIf } from "@angular/common";
import { ChangeDetectorRef, Component, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { Router, RouterLink } from "@angular/router";
import { SystemInfo } from "app/core/domains/system-management/information/system-info-model";
import { SystemInfoService } from "app/core/services/system-management/information/system-info.service";
import { SharedModule } from "app/shared/shared.module";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { eSystemInformationKey } from "app/core/enums/system-information-key.enum";

@Component({
    selector: "auth-sign-out",
    templateUrl: "./sign-out.component.html",
    encapsulation: ViewEncapsulation.None,
    standalone: true,
    imports: [NgIf, RouterLink, I18nPluralPipe, SharedModule],
})
export class AuthSignOutComponent implements OnInit, OnDestroy {
    countdown: number = 5;
    countdownMapping: any = {
        "=1": "# second",
        other: "# seconds",
    };
    private _unsubscribeAll: Subject<any> = new Subject<any>();
    public systemInfo: SystemInfo = new SystemInfo();
    public eSystemInformationKey = eSystemInformationKey;
    public favIcon: HTMLLinkElement = document.querySelector("#favIcon");
    public logoDefault: HTMLImageElement = document.querySelector("#splashScreenIcon");

    /**
     * Constructor
     */
    constructor(private _authService: AuthService, private _systemInfoService: SystemInfoService, private _changeDetectorRef: ChangeDetectorRef, private _router: Router, private _storageService: AppStorageService,) {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    /**
     * On init
     */
    ngOnInit(): void {
        // Sign out
        this._authService.signOut();

        // Redirect after the countdown
        timer(1000, 1000)
            .pipe(
                finalize(() => {
                    this._router.navigate(["sign-in"]);
                }),
                takeWhile(() => this.countdown > 0),
                takeUntil(this._unsubscribeAll),
                tap(() => this.countdown--),
            )
            .subscribe();

        this._systemInfoService.systemInfo$.pipe(takeUntil(this._unsubscribeAll)).subscribe((systemInfo) => {
            this.systemInfo = systemInfo;
            if (this.favIcon) {
                this.favIcon.href = this.systemInfo.getInfoValueByKey(eSystemInformationKey.Favicon);
            }
            if (this.logoDefault) {
                this.logoDefault.src = this.systemInfo.getInfoValueByKey(eSystemInformationKey.Logo);
                this._storageService.logoDefault = this.systemInfo.getInfoValueByKey(eSystemInformationKey.Logo);
            }
            this._changeDetectorRef.markForCheck();
        });
    }

    /**
     * On destroy
     */
    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }
}
