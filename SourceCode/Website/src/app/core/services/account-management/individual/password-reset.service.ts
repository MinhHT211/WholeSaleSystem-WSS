import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { ConfigService } from "app/core/configs/config.service";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { Observable } from "rxjs";

export interface ForgotPasswordRequest {
    Email: string;
}

export interface ResetPasswordRequest {
    Email: string;
    Code: string;
    NewPassword: string;
}

export interface ChangePasswordRequest {
    AccountId: number;
    CurrentPassword: string;
    NewPassword: string;
}

@Injectable({
    providedIn: "root",
})
export class PasswordResetService {
    private _apiBaseUrl: string = "";

    constructor(
        private _httpClient: HttpClient,
        private _configService: ConfigService,
    ) {
        this.loadConfig();
    }

    loadConfig(): void {
        const config = this._configService.getAPIConfig();
        if (config && config.account_management_api) {
            this._apiBaseUrl = config.account_management_api;
        }
    }

    /**
     * Send forgot password code to email
     */
    sendForgotPasswordCode(email: string): Observable<APIResponse<boolean>> {
        const request: ForgotPasswordRequest = { Email: email };
        return this._httpClient.post<APIResponse<boolean>>(
            `${this._apiBaseUrl}/api/Account/ForgotPassword/SendCode`,
            request
        );
    }

    /**
     * Verify code and reset password
     */
    resetPassword(email: string, code: string, newPassword: string): Observable<APIResponse<boolean>> {
        const request: ResetPasswordRequest = {
            Email: email,
            Code: code,
            NewPassword: newPassword,
        };
        return this._httpClient.post<APIResponse<boolean>>(
            `${this._apiBaseUrl}/api/Account/ForgotPassword/ResetPassword`,
            request
        );
    }

    /**
     * Change password for logged in user
     */
    changePassword(accountId: number, currentPassword: string, newPassword: string): Observable<APIResponse<boolean>> {
        const request: ChangePasswordRequest = {
            AccountId: accountId,
            CurrentPassword: currentPassword,
            NewPassword: newPassword,
        };
        return this._httpClient.post<APIResponse<boolean>>(
            `${this._apiBaseUrl}/api/Account/ChangePassword`,
            request
        );
    }
}
