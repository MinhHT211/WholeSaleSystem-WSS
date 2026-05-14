import { Injectable } from "@angular/core";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { AuthService } from "app/core/auth/auth.service";
import { ConfigService } from "app/core/configs/config.service";
import { LoggerService } from "../logger/logger.service";
import { HttpClient, HttpErrorResponse, HttpResponse } from "@angular/common/http";
import { NotificationService } from "../notification/notification.service";
import { DownloadedFile } from "app/core/domains/file/downloaded-file.model";
import { catchError, map, Observable, throwError } from "rxjs";
import { eNotificationType } from "app/core/utilities/notification.helper";

@Injectable({ providedIn: "root" })
export class FileService {
    private _apiBaseUrl: string = "";

    constructor(
        private configService: ConfigService,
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
            } catch {
                console.error(errorMessage, config);
            }
        }
    }

    // Public methods
    /**
     * Download a file from a given URL
     * @param filePath The path of the file to download
     */
    downloadFile(filePath: string): Observable<DownloadedFile> {
        const url = `${this._apiBaseUrl}/api/File/DownloadFile`;

        return this.httpClient
            .post(
                url,
                { FilePath: filePath },
                {
                    responseType: "blob",
                    observe: "response",
                },
            )
            .pipe(
                map((resp: HttpResponse<Blob>) => {
                    const blob = resp.body as Blob;
                    // Lấy tên file từ header (nếu server set Content-Disposition)
                    let suggestedName = `downloaded_file_${new Date().getTime()}`;
                    const cd = resp.headers.get("Content-Disposition") || resp.headers.get("content-disposition");
                    if (cd) {
                        const match = /filename\*?=(?:UTF-8'')?["']?([^"';]+)["']?/i.exec(cd);
                        if (match && match[1]) {
                            suggestedName = decodeURIComponent(match[1]);
                        }
                    }
                    return { blob, fileName: suggestedName };
                }),
                catchError((err: HttpErrorResponse) => {
                    this.loggerService.error("Tải file xuống thất bại - System error:", {
                        status: err.status,
                        message: err.message || err,
                    });
                    this.notificationService.showNotificationByErrorCode("Tải file thất bại", eNotificationType.ERROR);
                    return throwError(() => err);
                }),
            );
    }


    // Mở file HDSD qua endpoint DownloadManual
    openManual(filePath: string): void {
        const finalPath = this.ensurePdfExtIfDoc(filePath);
        const url = `${this._apiBaseUrl}/api/ShipmentInfo/DownloadInstructionManual?filePath=${encodeURIComponent(finalPath)}`;
        this.httpClient.get(url, { responseType: 'blob' }).subscribe({
            next: (blob) => {
                const fileURL = URL.createObjectURL(blob);
                window.open(fileURL);
            },
            error: () => {
                this.loggerService.error('Không thể mở file ' + filePath);
            },
        });
    }
 
    private ensurePdfExtIfDoc(path: string): string {
        if (!path) return path;
        if (path.endsWith('.docx')) return path.replace('.docx', '.pdf');
        if (path.endsWith('.doc')) return path.replace('.doc', '.pdf');
        return path;
    }
}
