import { ConfigService } from "app/core/configs/config.service";
import { catchError, defer, from, Observable, of, ReplaySubject, switchMap, tap, throwError } from "rxjs";

import { Injectable } from "@angular/core";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { AuthService } from "app/core/auth/auth.service";
import { SystemInfo } from "app/core/domains/system-management/information/system-info-model";
import { KeyCloakSetting } from "app/core/domains/system-management/information/keycloak-setting.model";
import { LoggerService } from "../../logger/logger.service";
import { HttpClient } from "@angular/common/http";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { ObjectMappingHelper } from "app/core/utilities/object-mapping.helper";
import { NotificationService } from '../../notification/notification.service';

@Injectable({ providedIn: "root" })
export class SystemInfoService {
    private _systemInfo: ReplaySubject<SystemInfo> = new ReplaySubject<SystemInfo>(1);
    private _apiBaseUrl: string = "";

    /**
     * Constructor
     */
    constructor(
        private configService: ConfigService,
        private storageService: AppStorageService,
        private loggerService: LoggerService,
        private httpClient: HttpClient,
        private notificationService: NotificationService
    ) {
        const config = this.configService.getAPIConfig();
        if (config && config.system_management_api) {
            this._apiBaseUrl = config.system_management_api;
        } else {
            const errorMessage = "Cấu hình system_management_api không hợp lệ";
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
     * Getter for system info
     */
    get systemInfo$(): Observable<SystemInfo> {
        return this._systemInfo.asObservable();
    }
    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Get system info
     */
    get(): Observable<SystemInfo> {
        const config = this.configService.getAPIConfig();
        const apiBaseUrl = config?.system_management_api ?? this._apiBaseUrl;

        if (!apiBaseUrl) {
            const err = "get: system_management_api chưa được cấu hình";
            this.loggerService.error(err, { config });
            return throwError(() => new Error(err));
        }

        return new Observable((observer) => {
            this.httpClient.get<APIResponse<SystemInfo>>(apiBaseUrl + "/api/System/" + this.storageService.systemId).subscribe(
            {
                next: (resp) => {
                    if(resp.Metadata.Code != "GEN-0")
                    {
                        this.loggerService.error("Lấy thông tin hệ thống thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                            systemId: this.storageService.systemId,
                        });

                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                    }
                    else
                    {
                        // Tạo instance mới của SystemInfo từ data nhận được
                        const systemInfo = ObjectMappingHelper.transform(resp.Data, SystemInfo);
                        this._systemInfo.next(systemInfo);
                        observer.next(systemInfo);
                        observer.complete();
                    }
                },
                error: (e) => {
                    this.loggerService.error("Lấy thông tin hệ thống thất bại - System error:", {
                        error: e.message || e,
                        systemId: this.storageService.systemId,
                        errorType: typeof e,
                    });
                },
            });
        });
    }

    /**
     * Get Keycloak setting
     */
    getKeycloak(): Observable<KeyCloakSetting> {
        const config = this.configService.getAPIConfig();
        const apiBaseUrl = config?.system_management_api ?? this._apiBaseUrl;

        if (!apiBaseUrl) {
            const err = "getKeycloak: system_management_api chưa được cấu hình";
            this.loggerService.error(err, { config });
            return throwError(() => new Error(err));
        }

        return new Observable((observer) => {
            this.httpClient.get<APIResponse<KeyCloakSetting>>(apiBaseUrl + "/api/System/getkeycloak/" + this.storageService.systemId).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Lấy thông tin Keycloak thất bại - Server response:", {
                            code: resp.Metadata.Code,
                            message: resp.Metadata.Message,
                        });
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                    } else {
                        this.storageService.keycloakSetting = resp.Data;
                        observer.next(resp.Data);
                        observer.complete();
                    }
                },
                error: (e) => {
                    this.loggerService.error("Lấy thông tin Keycloak thất bại - System error:", {
                        error: e.message || e,
                        errorType: typeof e,
                    });
                    observer.error(e);
                },
            });
        });
    }
}
