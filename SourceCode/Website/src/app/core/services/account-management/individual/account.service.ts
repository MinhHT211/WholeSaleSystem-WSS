import { ConfigService } from "app/core/configs/config.service";
import { AuthService } from "app/core/auth/auth.service";
import { LoggerService } from "app/core/services/logger/logger.service";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { BehaviorSubject, catchError, defer, from, map, Observable, of, switchMap, tap, throwError } from "rxjs";

import { Injectable } from "@angular/core";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { HttpClient } from "@angular/common/http";
import { AccountInfoExtra } from "app/core/domains/account-management/individual/account-extra.model";
import { AccountRelationship } from "app/core/domains/account-management/individual/account-relationship.model";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { NotificationService } from "../../notification/notification.service";
import { eNotificationType } from "app/core/utilities/notification.helper";

@Injectable({ providedIn: "root" })
export class AccountService {
    private _account: BehaviorSubject<AccountInfo> = new BehaviorSubject<AccountInfo>(new AccountInfo());
    private _accounts: BehaviorSubject<AccountInfo[]> = new BehaviorSubject<AccountInfo[]>([]);

    private _apiBaseUrl: string = "";

    // -----------------------------------------------------------------------------------------------------
    // @ Constructor
    // -----------------------------------------------------------------------------------------------------
    constructor(
        private configService: ConfigService,
        private storageService: AppStorageService,
        private authService: AuthService,
        private loggerService: LoggerService,
        private httpClient: HttpClient,
        private notificationService: NotificationService,
    ) {
        const config = this.configService.getAPIConfig();
        if (config && config.account_management_api) {
            this._apiBaseUrl = config.account_management_api;
        } else {
            const errorMessage = "Cấu hình account_management_api không hợp lệ";
            // Fallback to console if logger not ready
            try {
                this.loggerService.error(errorMessage, { config });
            } catch (error) {
                console.error(errorMessage, config);
            }
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Accessors
    // -----------------------------------------------------------------------------------------------------
    /**
     * Getter for account
     */
    get account$(): Observable<AccountInfo> {
        return this._account.asObservable();
    }

    setAccount(account: AccountInfo) {
        this._account.next(account);
    }

    /**
     * Getter for account info list
     */
    get accounts$(): Observable<AccountInfo[]> {
        return this._accounts.asObservable();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------
    /**
     * Get account info
     */
    // get(): Observable<AccountInfo> {
    //     // Create request
    //     const url = `${this._apiBaseUrl}/accounts/${this.storageService.accountInfoId}`;

    //     return new Observable((observer) => {
    //         this._account.next(new AccountInfo());
    //         observer.next(new AccountInfo());
    //     });
    // }
    getAccountLogin(): Observable<AccountInfo> {
        const url = `${this._apiBaseUrl}/api/Account/GetAccountInfoById?id=${this.storageService.accountInfoId}`;

        return new Observable<AccountInfo>((observer) => {
            const request = this.httpClient.get<APIResponse<AccountInfo>>(url);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Lấy thông tin tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    const o: any = resp.Data ?? {};
                    // Hydrate sâu sang instance class
                    const ac = Object.assign(new AccountInfo(), o);
                    if (ac.CreatedAt) ac.CreatedAt = ac.parseLocalIso(ac.CreatedAt as any);
                    if (ac.UpdatedAt) ac.UpdatedAt = ac.parseLocalIso(ac.UpdatedAt as any);
                    ac.AccountInfoExtras = (o.AccountInfoExtras ?? []).map((e: any) => Object.assign(new AccountInfoExtra(), e));
                    ac.AccountRelationships = (o.AccountRelationships ?? []).map((e: any) => Object.assign(new AccountRelationship(), e));

                    this._account.next(ac);
                    observer.next(ac);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy thông tin tài khoản thất bại - System error:", {
                        error: error.message || error,
                        actorId: this.storageService.accountInfoId,
                        errorType: typeof error,
                    });
                    observer.error(error);
                },
                complete: () => {
                    observer.complete();
                },
            });
        });
    }
    /**
     *
     * @returns
     */
    getAccounts(): Observable<AccountInfo[]> {
        const url = `${this._apiBaseUrl}/api/Account/GetAllAccountInfo`;

        return new Observable<AccountInfo[]>((observer) => {
            const request = this.httpClient.get<APIResponse<AccountInfo[]>>(url);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Lấy danh sách tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    // Hydrate sâu sang instance class
                    const accounts = (resp.Data ?? []).map((o: any) => {
                        const ac = Object.assign(new AccountInfo(), o);
                        if (ac.CreatedAt) ac.CreatedAt = ac.parseLocalIso(ac.CreatedAt as any);
                        if (ac.UpdatedAt) ac.UpdatedAt = ac.parseLocalIso(ac.UpdatedAt as any);
                        ac.AccountInfoExtras = (o.AccountInfoExtras ?? []).map((e: any) => Object.assign(new AccountInfoExtra(), e));
                        ac.AccountRelationships = (o.AccountRelationships ?? []).map((e: any) => Object.assign(new AccountRelationship(), e));

                        return ac;
                    });

                    this._accounts.next(accounts);
                    observer.next(accounts);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy danh sách tài khoản thất bại - System error:", {
                        error: error.message || error,
                        actorId: this.storageService.accountInfoId,
                        errorType: typeof error,
                    });
                    observer.error(error);
                },
                complete: () => {
                    observer.complete();
                },
            });
        });
    }

    addAndUpdateAccount(accountInfo: AccountInfo): Observable<AccountInfo> {
        const url = `${this._apiBaseUrl}/api/Account/AddOrUpdateAccount`;
        return new Observable<AccountInfo>((observer) => {
            const request = this.httpClient.post<APIResponse<AccountInfo>>(url, accountInfo);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Cập nhật tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    // Hydrate sâu sang instance class
                    const o: any = resp.Data ?? {};
                    const ac = Object.assign(new AccountInfo(), o);
                    if (ac.CreatedAt) ac.CreatedAt = ac.parseLocalIso(ac.CreatedAt as any);
                    if (ac.UpdatedAt) ac.UpdatedAt = ac.parseLocalIso(ac.UpdatedAt as any);
                    ac.AccountInfoExtras = (o.AccountInfoExtras ?? []).map((e: any) => Object.assign(new AccountInfoExtra(), e));
                    ac.AccountRelationships = (o.AccountRelationships ?? []).map((e: any) => Object.assign(new AccountRelationship(), e));

                    observer.next(ac);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật tài khoản thất bại - System error:", {
                        error: error.message || error,
                        actorId: this.storageService.accountInfoId,
                        errorType: typeof error,
                    });
                    observer.error(error);
                },
                complete: () => {
                    observer.complete();
                },
            });
        });
    }

    removeAccount(accountInfoId: number): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Account/RemoveAccount?id=${accountInfoId}`;

        return new Observable<boolean>((observer) => {
            const request = this.httpClient.delete<APIResponse<boolean>>(url);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Xóa tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                            accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    const currentAccounts = this._accounts.getValue() ?? [];
                    this._accounts.next(currentAccounts.filter((account) => account.AccountInfoId !== accountInfoId));

                    observer.next(resp.Data === true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Xóa tài khoản thất bại - System error:", {
                        error: error.message || error,
                        actorId: this.storageService.accountInfoId,
                        accountInfoId,
                        errorType: typeof error,
                    });
                    observer.error(error);
                },
                complete: () => {
                    observer.complete();
                },
            });
        });
    }
}
