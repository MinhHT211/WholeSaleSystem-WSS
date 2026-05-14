import { HttpClient } from '@angular/common/http';
import { Inject, Injectable, Injector } from '@angular/core';
import { ConfigService } from 'app/core/configs/config.service';
import { NGXLogger, NgxLoggerLevel } from 'ngx-logger';
import { catchError, Observable, throwError } from 'rxjs';

@Injectable({
    providedIn: 'root',
})
export class LoggerService {
    private _configService: ConfigService | undefined;

    constructor(
        private _logger: NGXLogger,
        private _http: HttpClient,
        private _injector: Injector
    ) {}

    private getConfigService(): ConfigService {
        if (!this._configService) {
            this._configService = this._injector.get(ConfigService);
        }
        return this._configService;
    }

    updateConfig() {
        const loggerConfig = this.getConfigService().getLoggerConfig();
        
        if (!loggerConfig) {
            console.warn('Logger config not available yet');
            return;
        }

        this._logger.updateConfig({
            level: NgxLoggerLevel[loggerConfig.level as keyof typeof NgxLoggerLevel],
            serverLogLevel: NgxLoggerLevel[loggerConfig.serverLogLevel as keyof typeof NgxLoggerLevel],
            serverLoggingUrl: loggerConfig.serverLoggingUrl,
            disableConsoleLogging: loggerConfig.disableConsoleLogging,
        });
    }

    // Log thông thường (mức độ thấp)
    log(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.log(message, additionalData);
        } else {
            this._logger.log(message);
        }
    }

    // Log ở mức độ Debug
    debug(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.debug(message, additionalData);
        } else {
            this._logger.debug(message);
        }
    }

    // Log ở mức độ Thông tin (Info)
    info(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.info(message, additionalData);
        } else {
            this._logger.info(message);
        }
    }

    // Log ở mức độ Cảnh báo (Warning)
    warn(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.warn(message, additionalData);
        } else {
            this._logger.warn(message);
        }
    }

    // Log ở mức độ Lỗi (Error)
    error(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.error(message, additionalData);
        } else {
            this._logger.error(message);
        }
    }

    // Log ở mức độ Fatal (thường dùng cho lỗi nghiêm trọng)
    fatal(message: any, additionalData?: any) {
        if (additionalData) {
            this._logger.fatal(message, additionalData);
        } else {
            this._logger.fatal(message);
        }
    }

    // Phương thức ghi log và gửi lên server
    logToServer(message: string, additionalData?: any): Observable<any> {
        const logPayload = { message, ...additionalData };
        const loggerConfig = this.getConfigService().getLoggerConfig();
        
        if (!loggerConfig?.serverLoggingUrl) {
            console.error('Server logging URL not configured');
            return throwError(() => new Error('Server logging URL not configured'));
        }

        return this._http
            .post(loggerConfig.serverLoggingUrl, logPayload)
            .pipe(
                catchError((error) => {
                    console.error('Không thể gửi log lên server', error);
                    return throwError(() => error);
                })
            );
    }
}