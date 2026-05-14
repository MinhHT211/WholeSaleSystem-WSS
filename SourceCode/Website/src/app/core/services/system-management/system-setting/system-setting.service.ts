import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { BehaviorSubject, catchError, map, Observable, tap, throwError } from "rxjs";
import { ConfigService } from "app/core/configs/config.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { LoggerService } from "app/core/services/logger/logger.service";
import { NotificationService } from "app/core/services/notification/notification.service";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { eNotificationType } from "app/core/utilities/notification.helper";
import { eSystemConfigKey } from "app/core/enums/system-setting/system-setting.enum";
import { SystemSetting } from "app/core/domains/system-management/system-setting/system-setting.model";

@Injectable({ providedIn: "root" })
export class SystemSettingService {
    private _setting: BehaviorSubject<SystemSetting | null> = new BehaviorSubject(null);
    private _settings: BehaviorSubject<SystemSetting[] | null> = new BehaviorSubject(null);

    private _apiBaseUrl: string = "";

    constructor(
        private configService: ConfigService,
        private storageService: AppStorageService,
        private loggerService: LoggerService,
        private httpClient: HttpClient,
        private notificationService: NotificationService,
    ) {
        const config = this.configService.getAPIConfig();
        if (config && config.system_management_api) {
            this._apiBaseUrl = config.system_management_api;
        } else {
            const errorMessage = "Cấu hình system_management_api không hợp lệ";
            try {
                this.loggerService.error(errorMessage, { config });
            } catch (error) {
                console.error(errorMessage, config);
            }
        }
    }

    get setting$(): Observable<SystemSetting> {
        return this._setting.asObservable();
    }

    get settings$(): Observable<SystemSetting[]> {
        return this._settings.asObservable();
    }


    /**
     * Get all system settings
     */
    getAllSystemSettings(): Observable<SystemSetting[]> {
        const url = `${this._apiBaseUrl}/api/SystemSetting/GetAllSystemSettings`;
        return this.httpClient.get<APIResponse<SystemSetting[]>>(url).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Lấy danh sách cài đặt hệ thống thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi lấy danh sách cài đặt hệ thống");
                }

                const list = (res.Data ?? []).map((o: any) => Object.assign(new SystemSetting(), o));
                return list;
            }),
            tap((settings) => this._settings.next(settings)),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Lấy danh sách cài đặt hệ thống thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }

    /**
     * Get system setting by key
     */
    getSystemSettingByKey(key: eSystemConfigKey): Observable<SystemSetting | null> {
        const url = `${this._apiBaseUrl}/api/SystemSetting/GetSystemSettingByKey?key=${key}`;
        return this.httpClient.get<APIResponse<SystemSetting | null>>(url).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Lấy cài đặt hệ thống thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi lấy cài đặt hệ thống");
                }

                if (!res?.Data) return null;
                return Object.assign(new SystemSetting(), res.Data);
            }),
            tap((setting) => {
                if (setting) this._setting.next(setting);
            }),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Lấy cài đặt hệ thống thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }

    /**
     * Update system setting
     */
    updateSystemSetting(setting: SystemSetting): Observable<SystemSetting> {
        const url = `${this._apiBaseUrl}/api/SystemSetting/UpdateSystemSetting`;
        return this.httpClient.put<APIResponse<SystemSetting>>(url, setting).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Cập nhật cài đặt hệ thống thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi cập nhật cài đặt hệ thống");
                }

                const data = res?.Data;
                if (!data) {
                    this.loggerService.error("Cập nhật cài đặt hệ thống thất bại:", {});
                    throw new Error("Dữ liệu cài đặt hệ thống rỗng");
                }

                return Object.assign(new SystemSetting(), data);
            }),
            tap((updated) => {
                this._setting.next(updated);
                const currentList = this._settings.value || [];
                const index = currentList.findIndex((s) => s.SystemSettingId === updated.SystemSettingId);
                if (index >= 0) {
                    currentList[index] = updated;
                    this._settings.next([...currentList]);
                }
            }),
            catchError((err) => {
                const code = err?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Cập nhật cài đặt hệ thống thất bại:", {
                    error: err,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => err);
            }),
        );
    }
}