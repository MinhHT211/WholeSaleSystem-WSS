import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { Subject, takeUntil } from "rxjs";

import { BooleanInput } from "@angular/cdk/coercion";
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, Input, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { MatButtonModule } from "@angular/material/button";
import { MatDividerModule } from "@angular/material/divider";
import { MatIconModule } from "@angular/material/icon";
import { MatMenuModule } from "@angular/material/menu";
import { Router } from "@angular/router";
import { TranslocoModule } from "@jsverse/transloco";
import { CommonModule } from '@angular/common';
@Component({
    selector: "user",
    standalone: true,
    templateUrl: "./user.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    exportAs: "user",
    imports: [MatButtonModule, MatMenuModule, MatIconModule, MatDividerModule, TranslocoModule, CommonModule],
})
export class UserComponent implements OnInit, OnDestroy {
    /* eslint-disable @typescript-eslint/naming-convention */
    static ngAcceptInputType_showAvatar: BooleanInput;
    /* eslint-enable @typescript-eslint/naming-convention */

    @Input() showAvatar: boolean = true;
    account: AccountInfo = new AccountInfo();
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor(
        private _changeDetectorRef: ChangeDetectorRef,
        private _router: Router,
        private _accountService: AccountService,
    ) { }

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    /**
     * On init
     */
    ngOnInit(): void {
        // Subscribe to user changes
        this._accountService.account$.pipe(takeUntil(this._unsubscribeAll)).subscribe((account: AccountInfo) => {
            if (account) {
                this.account = account;

            } else {
                this.account = new AccountInfo();

            }
            // Mark for check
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

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Sign out
     */
    signOut(): void {
        this._router.navigate(["/sign-out"]);
    }
}
