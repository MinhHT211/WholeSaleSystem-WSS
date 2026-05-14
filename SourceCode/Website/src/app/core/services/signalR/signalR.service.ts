import { Injectable } from "@angular/core";
import * as signalR from "@microsoft/signalr";
import { Observable, Subject } from "rxjs";
import { LoggerService } from "app/core/services/logger/logger.service";

@Injectable({
    providedIn: "root",
})
export class SignalRService {
    protected hubConnection: signalR.HubConnection;
    protected url: string;

    private _reconnected$ = new Subject<void>();
    public reconnected$ = this._reconnected$.asObservable();

    private readonly MAX_RETRY_ATTEMPTS = 10;
    private readonly RETRY_DELAYS_MS = [0, 2000, 5000, 10000, 30000, 60000, 120000, 180000, 240000, 300000];

    constructor(protected loggerService: LoggerService) {
    }

    public startConnection(): Observable<void> {
        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(this.url)
            .withAutomaticReconnect(this.RETRY_DELAYS_MS)
            .build();

        this.hubConnection.onreconnecting((error) => {
            this.loggerService.error("SignalR đang reconnect...", {
                url: this.url,
                error: error,
            });
        });

        this.hubConnection.onreconnected((connectionId) => {
            this.loggerService.error("SignalR đã reconnect thành công.", {
                url: this.url,
                connectionId: connectionId,
            });
            this._reconnected$.next();
        });

        this.hubConnection.onclose((error) => {
            this.loggerService.error("SignalR connection đã đóng. Bắt đầu manual reconnect...", {
                url: this.url,
                error: error,
            });
            this._manualReconnect();
        });

        return new Observable<void>((observer) => {
            this.hubConnection
                .start()
                .then(() => {
                    observer.next();
                    observer.complete();
                })
                .catch((error) => {
                    this.loggerService.error("Lỗi khi kết nối SignalR hub:", {
                        url: this.url,
                        error: error,
                    });
                    console.error("Error connecting to SignalR hub:", error);
                    observer.error(error);
                    this._manualReconnect();
                });
        });
    }

    private _manualReconnect(attempt: number = 0): void {
        if (attempt >= this.MAX_RETRY_ATTEMPTS) {
            this.loggerService.error("SignalR: Đã vượt quá số lần retry tối đa.", {
                url: this.url,
                maxAttempts: this.MAX_RETRY_ATTEMPTS,
            });
            return;
        }

        const delay = this.RETRY_DELAYS_MS[Math.min(attempt, this.RETRY_DELAYS_MS.length - 1)];

        setTimeout(() => {
            if (this.hubConnection?.state === signalR.HubConnectionState.Disconnected) {
                this.hubConnection
                    .start()
                    .then(() => {
                        this.loggerService.error("SignalR manual reconnect thành công.", {
                            url: this.url,
                            attempt: attempt + 1,
                        });
                        this._reconnected$.next();
                    })
                    .catch((error) => {
                        this.loggerService.error("SignalR manual reconnect thất bại. Thử lại...", {
                            url: this.url,
                            attempt: attempt + 1,
                            error: error,
                        });
                        this._manualReconnect(attempt + 1);
                    });
            }
        }, delay);
    }
}
