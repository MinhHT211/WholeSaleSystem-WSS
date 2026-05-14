import { AuthUtils } from "app/core/auth/auth.utils";
import { CookieService } from "ngx-cookie-service";
import { catchError, finalize, Observable, of, shareReplay, switchMap, throwError } from "rxjs";
import { inject, Injectable } from "@angular/core";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { ConfigService } from "../configs/config.service";
import { LoggerService } from "../services/logger/logger.service";
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";

import { NotificationService } from "../services/notification/notification.service";

@Injectable({ providedIn: "root" })
export class AuthService {
    private _authenticated: boolean = false;
    private _cookieService = inject(CookieService);
    private _refreshing$: Observable<string> | null = null;

    constructor(
        private storageService: AppStorageService,
        private loggerService: LoggerService,
        private httpClient: HttpClient
    ) {
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Sign in
     *
     * @param credentials
     */
    signIn(credentials: { username: string; password: string; rememberMe: boolean }): Observable<any> {
        if (this._authenticated) {
            return throwError(() => new Error("User is already logged in."));
        }

        const keycloakSetting = this.storageService.keycloakSetting;
        if (!keycloakSetting) {
            return throwError(() => new Error("Keycloak setting không tồn tại trong storage."));
        }

        const tokenUrl = `${keycloakSetting.ServerUrl}/realms/${keycloakSetting.Realm}/protocol/openid-connect/token`;
        let body = new HttpParams()
            .set("grant_type", "password")
            .set("client_id", keycloakSetting.Audience)
            .set("username", credentials.username)
            .set("password", credentials.password);
        const headers = new HttpHeaders({ "Content-Type": "application/x-www-form-urlencoded" });

        return new Observable((observer) => {
            this.httpClient.post<any>(tokenUrl, body, { headers }).subscribe({
                next: (resp) => {
                    try {
                        const accessToken: string = resp.access_token;
                        const refreshToken: string = resp.refresh_token;
                        const tokenPayload = AuthUtils.decodeToken(accessToken);
                        const accountInfoId: number = +(tokenPayload?.accountInfoId ?? 0);
                        const accountGroupInfoId: number = +(tokenPayload?.accountGroupInfoId ?? 0);
                        const roleId: number = +(tokenPayload?.roleId ?? 0);
                        const organizationInfoId: number = +(tokenPayload?.organizationInfoId ?? 0);

                        this._authenticated = true;
                        this.storageService.authenticated = this._authenticated;
                        this.storageService.accessToken = accessToken;
                        this.storageService.refreshToken = refreshToken;
                        this.storageService.accountInfoId = accountInfoId;
                        this.storageService.accountGroupInfoId = accountGroupInfoId;
                        this.storageService.roleId = roleId;
                        this.storageService.organizationInfoId = organizationInfoId;
                        this.storageService.username = credentials.username;
                        this._cookieService.set("remember", credentials.rememberMe ? "true" : "false");
                        observer.next(true);
                        observer.complete();
                    } catch (e) {
                        this.loggerService.error("Đăng nhập thất bại - Lỗi xử lý token:", { error: e });
                        this._authenticated = false;
                        this.storageService.authenticated = false;
                        observer.error(e);
                    }
                },
                error: (error) => {
                    this.loggerService.error("Đăng nhập thất bại - System error:", {
                        error: error?.message || error,
                        userName: credentials.username,
                        status: error?.status,
                        statusText: error?.statusText,
                        oauthError: error?.error?.error,
                        oauthErrorDescription: error?.error?.error_description,
                        errorBody: error?.error,
                        errorType: typeof error,
                    });
                    this._authenticated = false;
                    this.storageService.authenticated = this._authenticated;
                    observer.error(error);
                },
            });
        });
    }

    /**
     * Sign in using the refresh token via Keycloak.
     * Tries to exchange the stored refresh_token for a new access_token.
     * If the refresh_token is expired, the session is fully invalidated.
     */
    signInUsingToken(): Observable<boolean> {
        const keycloakSetting = this.storageService.keycloakSetting;
        if (!keycloakSetting) {
            return throwError(() => new Error("Keycloak setting không tồn tại trong storage."));
        }

        const refreshToken = this.storageService.refreshToken;
        if (!refreshToken) {
            return of(false);
        }

        const tokenUrl = `${keycloakSetting.ServerUrl}/realms/${keycloakSetting.Realm}/protocol/openid-connect/token`;
        let body = new HttpParams()
            .set("grant_type", "refresh_token")
            .set("client_id", keycloakSetting.Audience)
            .set("refresh_token", refreshToken);
        const headers = new HttpHeaders({ "Content-Type": "application/x-www-form-urlencoded" });

        return new Observable((observer) => {
            this.httpClient.post<any>(tokenUrl, body, { headers }).subscribe({
                next: (resp) => {
                    try {
                        const accessToken: string = resp.access_token;
                        const newRefreshToken: string = resp.refresh_token;
                        const tokenPayload = AuthUtils.decodeToken(accessToken);
                        const accountInfoId: number = +(tokenPayload?.accountInfoId ?? 0);
                        const accountGroupInfoId: number = +(tokenPayload?.accountGroupInfoId ?? 0);
                        const roleId: number = +(tokenPayload?.roleId ?? 0);
                        const organizationInfoId: number = +(tokenPayload?.organizationInfoId ?? 0);
                        const username: string = tokenPayload?.preferred_username ?? '';

                        this._authenticated = true;
                        this.storageService.authenticated = this._authenticated;
                        this.storageService.accessToken = accessToken;
                        this.storageService.refreshToken = newRefreshToken;
                        this.storageService.accountInfoId = accountInfoId;
                        this.storageService.accountGroupInfoId = accountGroupInfoId;
                        this.storageService.roleId = roleId;
                        this.storageService.organizationInfoId = organizationInfoId;
                        this.storageService.username = username;

                        observer.next(true);
                        observer.complete();
                    } catch (e) {
                        this.loggerService.error("Đăng nhập bằng token thất bại - Lỗi xử lý token:", { error: e });
                        this._authenticated = false;
                        this.storageService.authenticated = false;
                        observer.error(e);
                    }
                },
                error: (e) => {
                    this.loggerService.error("Đăng nhập bằng token thất bại - Refresh token hết hạn hoặc không hợp lệ:", {
                        error: e.message || e,
                        errorType: typeof e,
                    });
                    this._authenticated = false;
                    this.storageService.authenticated = false;
                    observer.error(e);
                },
            });
        });
    }

    /**
     * Sign out
     */
    signOut() {
        // this.loggerService.debug("Đăng xuất:", {
        //     accountId: this.storageService.accountInfoId,
        //     userName: this.storageService.username,
        // });

        this.storageService.clearStorage();
        
        this._cookieService.deleteAll();

        // Set the authenticated flag to false
        this._authenticated = false;

        // Return the observable
        return of(true);
    }

    /**
     * Refresh token via Keycloak.
     * Deduplicates concurrent calls — only one HTTP request is made at a time.
     */
    refreshToken(): Observable<string> {
        if (this._refreshing$) {
            return this._refreshing$;
        }

        const keycloakSetting = this.storageService.keycloakSetting;
        if (!keycloakSetting) {
            return throwError(() => new Error("Keycloak setting không tồn tại trong storage."));
        }

        const storedRefreshToken = this.storageService.refreshToken;
        if (!storedRefreshToken) {
            return throwError(() => new Error("Refresh token không tồn tại trong storage."));
        }

        const tokenUrl = `${keycloakSetting.ServerUrl}/realms/${keycloakSetting.Realm}/protocol/openid-connect/token`;
        let body2 = new HttpParams()
            .set("grant_type", "refresh_token")
            .set("client_id", keycloakSetting.Audience)
            .set("refresh_token", storedRefreshToken);
        const headers2 = new HttpHeaders({ "Content-Type": "application/x-www-form-urlencoded" });

        this._refreshing$ = this.httpClient.post<any>(tokenUrl, body2, { headers: headers2 }).pipe(
            switchMap((resp) => {
                try {
                    const accessToken: string = resp.access_token;
                    const newRefreshToken: string = resp.refresh_token;
                    const tokenPayload = AuthUtils.decodeToken(accessToken);
                    const accountInfoId: number = +(tokenPayload?.accountInfoId ?? 0);
                    const accountGroupInfoId: number = +(tokenPayload?.accountGroupInfoId ?? 0);
                    const roleId: number = +(tokenPayload?.roleId ?? 0);
                    const organizationInfoId: number = +(tokenPayload?.organizationInfoId ?? 0);
                    const username: string = tokenPayload?.preferred_username ?? '';

                    this._authenticated = true;
                    this.storageService.authenticated = true;
                    this.storageService.accessToken = accessToken;
                    this.storageService.refreshToken = newRefreshToken;
                    this.storageService.accountInfoId = accountInfoId;
                    this.storageService.accountGroupInfoId = accountGroupInfoId;
                    this.storageService.roleId = roleId;
                    this.storageService.organizationInfoId = organizationInfoId;
                    this.storageService.username = username;

                    return of(accessToken);
                } catch (e) {
                    return throwError(() => e);
                }
            }),
            catchError((error) => {
                this.loggerService.error("Refresh token thất bại:", {
                    error: error.message || error,
                    errorType: typeof error,
                });
                this._authenticated = false;
                this.storageService.authenticated = false;
                this.storageService.clearStorage();
                return throwError(() => error);
            }),
            finalize(() => {
                this._refreshing$ = null;
            }),
            shareReplay(1),
        );

        return this._refreshing$;
    }

    /**
     * Check the authentication status
     */
    check(): Observable<boolean> {
        const accessToken = this.storageService.accessToken;

        // Nếu không có accessToken, trả về false
        if (!accessToken) {
            return of(false);
        }

        // Nếu token đã hết hạn, thử làm mới token
        if (AuthUtils.isTokenExpired(accessToken)) {
            return this.refreshToken().pipe(
                switchMap((newToken: string) => of(!!newToken)),
                catchError((err) => {
                    this.signOut();
                    return of(false);
                }),
            );
        }

        // Nếu token còn hiệu lực và chưa xác thực (ví dụ sau reload trang),
        // không cần gọi Keycloak lại — access token vẫn valid, chỉ restore state.
        if (!this._authenticated) {
            this._authenticated = true;
            this.storageService.authenticated = true;
            return of(true);
        }

        // Nếu đã xác thực, trả về true
        return of(true);
    }
}
