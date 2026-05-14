import { ConfigService } from "app/core/configs/config.service";
import { AuthService } from "app/core/auth/auth.service";
import { LoggerService } from "app/core/services/logger/logger.service";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { BehaviorSubject, catchError, defer, from, map, Observable, of, switchMap, tap, throwError } from "rxjs";

import { Injectable } from "@angular/core";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { HttpClient } from "@angular/common/http";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { AccountGroupInfoExtra } from "app/core/domains/account-management/individual/account-group-extra.model";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { NotificationService } from "../../notification/notification.service";
import { eNotificationType } from "app/core/utilities/notification.helper";

@Injectable({ providedIn: "root" })
export class AccountGroupService {
    private _accountGroup: BehaviorSubject<AccountGroupInfo> = new BehaviorSubject<AccountGroupInfo>(new AccountGroupInfo());
    private _accountGroups: BehaviorSubject<AccountGroupInfo[]> = new BehaviorSubject<AccountGroupInfo[]>([]);
    // accountInfo$: any;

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
    get accountGroup$(): Observable<AccountGroupInfo> {
        return this._accountGroup.asObservable();
    }

    // setAccount(account: AccountInfo) {
    //     this._account.next(account);
    // }

    /**
     * Getter for account info list
     */
    get accountGroups$(): Observable<AccountGroupInfo[]> {
        return this._accountGroups.asObservable();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     *
     * @returns
     */
    getAccountGroups(): Observable<AccountGroupInfo[]> {
        const url = `${this._apiBaseUrl}/api/AccountGroup/GetAllAccountGroupInfo`;
        return new Observable<AccountGroupInfo[]>((observer) => {
            const request = this.httpClient.get<APIResponse<AccountGroupInfo[]>>(url);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Lấy danh sách nhóm tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    // Hydrate sâu sang instance class
                    const groups = (resp.Data ?? []).map((o: any) => {
                        const ag = Object.assign(new AccountGroupInfo(), o);
                        if (ag.CreatedAt) ag.CreatedAt = ag.parseLocalIso(ag.CreatedAt as any);
                        if (ag.UpdatedAt) ag.UpdatedAt = ag.parseLocalIso(ag.UpdatedAt as any);
                        ag.AccountGroupInfoExtras = (o.AccountGroupInfoExtras ?? []).map((e: any) => Object.assign(new AccountGroupInfoExtra(), e));

                        return ag;
                    });

                    this._accountGroups.next(groups);
                    observer.next(groups);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy danh sách nhóm tài khoản thất bại - System error:", {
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

    addAndUpdateAccountGroup(accountGroupInfo: AccountGroupInfo): Observable<AccountGroupInfo> {
        const url = `${this._apiBaseUrl}/api/AccountGroup/AddOrUpdateAccountGroup`;
        return new Observable<AccountGroupInfo>((observer) => {
            const request = this.httpClient.post<APIResponse<AccountGroupInfo>>(url, accountGroupInfo);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Cập nhật nhóm tài khoản thất bại - Server response:", {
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
                    const ag = Object.assign(new AccountGroupInfo(), o);
                    if (ag.CreatedAt) ag.CreatedAt = ag.parseLocalIso(ag.CreatedAt as any);
                    if (ag.UpdatedAt) ag.UpdatedAt = ag.parseLocalIso(ag.UpdatedAt as any);
                    ag.AccountGroupInfoExtras = (o.AccountGroupInfoExtras ?? []).map((e: any) => Object.assign(new AccountGroupInfoExtra(), e));

                    observer.next(ag);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật nhóm tài khoản thất bại - System error:", {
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

    removeAccountGroup(accountGroupInfoId: number): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/AccountGroup/RemoveAccountGroup?id=${accountGroupInfoId}`;

        return new Observable<boolean>((observer) => {
            const request = this.httpClient.delete<APIResponse<boolean>>(url);

            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Xóa nhóm tài khoản thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            actorId: this.storageService.accountInfoId,
                            accountGroupInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    const currentGroups = this._accountGroups.getValue() ?? [];
                    this._accountGroups.next(currentGroups.filter((group) => group.AccountGroupInfoId !== accountGroupInfoId));

                    observer.next(resp.Data === true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Xóa nhóm tài khoản thất bại - System error:", {
                        error: error.message || error,
                        actorId: this.storageService.accountInfoId,
                        accountGroupInfoId,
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

    getAccountGroupById(id: string): Observable<AccountGroupInfo> {
    const url = `${this._apiBaseUrl}/api/AccountGroup/GetAccountGroupInfoById?id=${id}`;

    return new Observable<AccountGroupInfo>((observer) => {
        const request = this.httpClient.get<APIResponse<AccountGroupInfo>>(url);

        request.subscribe({
            next: (resp) => {
                if (resp.Metadata.Code != "GEN-0") {
                    this.loggerService.error("Lấy thông tin nhóm tài khoản thất bại - Server response:", {
                        code: resp.Metadata.Code,
                        message: resp.Metadata.Message,
                        actorId: this.storageService.accountInfoId,
                        accountGroupId: id,
                    });
                    this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                    observer.error(resp.Metadata.Message);
                    return;
                }

                // Hydrate sâu sang instance class
                const ag = Object.assign(new AccountGroupInfo(), resp.Data);
                if (ag.CreatedAt) ag.CreatedAt = ag.parseLocalIso(ag.CreatedAt as any);
                if (ag.UpdatedAt) ag.UpdatedAt = ag.parseLocalIso(ag.UpdatedAt as any);
                ag.AccountGroupInfoExtras = (resp.Data.AccountGroupInfoExtras ?? []).map((e: any) => Object.assign(new AccountGroupInfoExtra(), e));

                this._accountGroup.next(ag);
                observer.next(ag);
                observer.complete();
            },
            error: (error) => {
                this.loggerService.error("Lấy thông tin nhóm tài khoản thất bại - System error:", {
                    error: error.message || error,
                    actorId: this.storageService.accountInfoId,
                    accountGroupId: id,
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

    // Trong AccountGroupService (hoặc service phù hợp)
    getAccountGroupInfosByFilter(filters: any): Observable<AccountGroupInfo[]> {
        const url = `${this._apiBaseUrl}/api/AccountGroup/GetAccountGroupInfosByFilter`; // đổi nếu route khác

        return new Observable<AccountGroupInfo[]>((observer) => {
            const request = this.httpClient.post<APIResponse<AccountGroupInfo[]>>(url, filters);

            request.subscribe({
                next: (resp) => {
                    if (resp?.Metadata?.Code !== "GEN-0") {
                        this.loggerService.error("Lấy danh sách nhóm tài khoản thất bại - Server response:", {
                            code: resp?.Metadata?.Code,
                            message: resp?.Metadata?.Message,
                            actorId: this.storageService.accountInfoId,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp?.Metadata?.Message || "Server error");
                        return;
                    }

                    // Hydrate danh sách sang instance class
                    const list = (resp.Data ?? []).map((o: any) => {
                        const ag = Object.assign(new AccountGroupInfo(), o);
                        if (ag.CreatedAt) ag.CreatedAt = ag.parseLocalIso(ag.CreatedAt);
                        if (ag.UpdatedAt) ag.UpdatedAt = ag.parseLocalIso(ag.UpdatedAt);
                        ag.AccountGroupInfoExtras = (o.AccountGroupInfoExtras ?? []).map((e: any) => Object.assign(new AccountGroupInfoExtra(), e));
                        return ag;
                    });

                    observer.next(list);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy danh sách nhóm tài khoản thất bại - System error:", {
                        error: error?.message || error,
                        actorId: this.storageService.accountInfoId,
                        errorType: typeof error,
                    });
                    observer.error(error);
                },
                complete: () => observer.complete(),
            });
        });
    }
}
