import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { appStorageKeys } from "app/core/app-storage/app.storage";
import { LoggerService } from "app/core/services/logger/logger.service";
import { catchError, forkJoin, Observable, of, tap, throwError } from "rxjs";

export interface APIConfig {
    system_management_api: string;
    account_management_api: string;
    organization_management_api: string;
}

export interface LoggerConfig {
    level: string; // Logging level (e.g., 'DEBUG', 'INFO')
    serverLogLevel: string; // Minimum level for server-side logging
    serverLoggingUrl: string; // URL to send logs to the server
    disableConsoleLogging: boolean; // Flag to disable console logging
}

export interface AppConfig {
    webAssetRoot: string; // Root path for web assets
}

@Injectable({
    providedIn: "root",
})
export class ConfigService {
    // Api config
    private apiConfigUrl: string;
    private apiConfig: APIConfig | undefined;

    // Logger config
    private loggerConfigUrl: string;
    private loggerConfig: LoggerConfig | undefined;

    // App config
    private appConfigUrl: string;
    private appConfig: AppConfig | undefined;

    constructor(private _http: HttpClient) {
        this.apiConfigUrl = `configs/api-config.${appStorageKeys.runMode}.json`;
        this.loggerConfigUrl = `configs/logger-config.${appStorageKeys.runMode}.json`;
        this.appConfigUrl = `configs/app-config.${appStorageKeys.runMode}.json`;
    }

    loadConfigs(): Observable<[APIConfig, LoggerConfig, AppConfig]> {
        const loadApiConfig$ = this._http.get<APIConfig>(this.apiConfigUrl).pipe(
            tap((config) => {
                // Gán cấu hình vào thuộc tính apiConfig sau khi tải thành công
                this.apiConfig = config;
            }),
            catchError((error) => {
                console.error("Lỗi khi tải cấu hình API:", error);
                return of({
                    system_management_api: "",
                    account_management_api: "",
                    organization_management_api: "",
                    shipment_management_api: "",
                    vendor_management_api: "",
                    report_management_api: "",
                    billing_management_api: "",
                    commission_management_api: "",
                } as any as APIConfig);
            }),
        );

        const loadLoggerConfig$ = this._http.get<LoggerConfig>(this.loggerConfigUrl).pipe(
            tap((config) => {
                // Gán cấu hình vào thuộc tính loggerConfig sau khi tải thành công
                this.loggerConfig = config;
            }),
            catchError((error) => {
                console.error("Lỗi khi tải cấu hình Logger:", error);
                return of({
                    level: "DEBUG",
                    serverLogLevel: "ERROR",
                    serverLoggingUrl: "",
                    disableConsoleLogging: false,
                });
            }),
        );

        const loadAppConfig$ = this._http.get<AppConfig>(this.appConfigUrl).pipe(
            tap((config) => {
                // Gán cấu hình vào thuộc tính appConfig sau khi tải thành công
                this.appConfig = config;
            }),
            catchError((error) => {
                console.error("Lỗi khi tải cấu hình Ứng dụng:", error);
                return of({ webAssetRoot: "" });
            }),
        );

        return forkJoin([loadApiConfig$, loadLoggerConfig$, loadAppConfig$]);
    }

    getAPIConfig(): APIConfig | undefined {
        return this.apiConfig;
    }

    setAPIConfig(config: APIConfig): void {
        this.apiConfig = config;
    }

    getLoggerConfig(): LoggerConfig | undefined {
        return this.loggerConfig;
    }

    setLoggerConfig(config: LoggerConfig): void {
        this.loggerConfig = config;
    }

    getAppConfig(): AppConfig | undefined {
        return this.appConfig;
    }

    setAppConfig(config: AppConfig): void {
        this.appConfig = config;
    }
}
