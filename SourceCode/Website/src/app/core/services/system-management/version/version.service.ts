import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { BehaviorSubject, catchError, map, Observable, tap, throwError } from "rxjs";
import { ConfigService } from "app/core/configs/config.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { LoggerService } from "app/core/services/logger/logger.service";
import { NotificationService } from "app/core/services/notification/notification.service";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { eNotificationType } from "app/core/utilities/notification.helper";
import { VersionInfo } from "app/core/domains/system-management/version/version.model";

@Injectable({ providedIn: "root" })
export class VersionInfoService {
    private _versionInfo: BehaviorSubject<VersionInfo | null> = new BehaviorSubject(null);
    private _versionInfos: BehaviorSubject<VersionInfo[] | null> = new BehaviorSubject(null);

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

    get versionInfo$(): Observable<VersionInfo> {
        return this._versionInfo.asObservable();
    }

    get versionInfos$(): Observable<VersionInfo[]> {
        return this._versionInfos.asObservable();
    }

    // ─── Get all ─────────────────────────────────────────────────────────────────

    getAllVersionInfos(): Observable<VersionInfo[]> {
        const url = `${this._apiBaseUrl}/api/VersionInfo/GetAllVersionInfos`;
        return this.httpClient.get<APIResponse<VersionInfo[]>>(url).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Lấy danh sách version thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi lấy danh sách version");
                }

                const list = (res.Data ?? []).map((o: any) => Object.assign(new VersionInfo(), o));
                return list;
            }),
            tap((list) => this._versionInfos.next(list)),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Lấy danh sách version thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }

    // ─── Get by id ────────────────────────────────────────────────────────────────

    getVersionInfoById(versionInfoId: number): Observable<VersionInfo | null> {
        const url = `${this._apiBaseUrl}/api/VersionInfo/GetVersionInfoById?versionInfoId=${versionInfoId}`;
        return this.httpClient.get<APIResponse<VersionInfo | null>>(url).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Lấy version thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi lấy version");
                }

                if (!res?.Data) return null;
                return Object.assign(new VersionInfo(), res.Data);
            }),
            tap((item) => {
                if (item) this._versionInfo.next(item);
            }),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Lấy version thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }

    // ─── Add ─────────────────────────────────────────────────────────────────────

    addVersionInfo(versionInfo: VersionInfo): Observable<VersionInfo> {
        const url = `${this._apiBaseUrl}/api/VersionInfo/AddVersionInfo`;
        return this.httpClient.post<APIResponse<VersionInfo>>(url, versionInfo).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Thêm version thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi thêm version");
                }

                const data = res?.Data;
                if (!data) throw new Error("Dữ liệu version rỗng");
                return Object.assign(new VersionInfo(), data);
            }),
            tap((added) => {
                this._versionInfo.next(added);
                const currentList = this._versionInfos.value ?? [];
                this._versionInfos.next([...currentList, added]);
            }),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Thêm version thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }

    // ─── Update ───────────────────────────────────────────────────────────────────

    updateVersionInfo(versionInfo: VersionInfo): Observable<VersionInfo> {
        const url = `${this._apiBaseUrl}/api/VersionInfo/UpdateVersionInfo`;
        return this.httpClient.put<APIResponse<VersionInfo>>(url, versionInfo).pipe(
            map((res) => {
                if (res?.Metadata?.Code && res.Metadata.Code !== "GEN-0") {
                    this.loggerService.error("Cập nhật version thất bại - Server response:", {
                        code: res.Metadata.Code,
                        message: res.Metadata.Message,
                    });
                    this.notificationService.showNotificationByErrorCode(res.Metadata.Code, eNotificationType.ERROR);
                    throw new Error(res.Metadata.Message || "Lỗi cập nhật version");
                }

                const data = res?.Data;
                if (!data) throw new Error("Dữ liệu version rỗng");
                return Object.assign(new VersionInfo(), data);
            }),
            tap((updated) => {
                this._versionInfo.next(updated);
                const currentList = this._versionInfos.value ?? [];
                const index = currentList.findIndex((v) => v.VersionInfoId === updated.VersionInfoId);
                if (index >= 0) {
                    currentList[index] = updated;
                    this._versionInfos.next([...currentList]);
                }
            }),
            catchError((error) => {
                const code = error?.error?.Metadata?.Code;
                if (code) {
                    this.notificationService.showNotificationByErrorCode(code, eNotificationType.ERROR);
                }
                this.loggerService.error("Cập nhật version thất bại:", {
                    error,
                    actorId: this.storageService.accountInfoId,
                });
                return throwError(() => error);
            }),
        );
    }
}