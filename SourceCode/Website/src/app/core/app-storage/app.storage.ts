import { Injectable } from "@angular/core";
import { eSystemIdentity } from "../enums/system-identity.enum";
import { KeyCloakSetting } from "../domains/system-management/information/keycloak-setting.model";
import { CryptoHelper } from "../utilities/crypto.helper";

export interface AppStorageKeys {
    system_id: number;

    //
    runMode: string;

    // Auth storage
    accessToken: string;
    refreshToken: string;
    accountInfoId: string;
    accountGroupInfoId: string;
    roleId: string;
    organizationInfoId: string;
    username: string;
    displayname: string;
    rememberLogin: string;
    authenticated: string;
    logoDefault: string;
    keycloakSetting: string;
    uiLanguage: string;
}

export const appStorageKeys: AppStorageKeys = {
    system_id: eSystemIdentity.ServiBotSystem,

    runMode: "local", // 'dev' or 'local' or 'uat' or 'prod'
    accessToken: "SBS.accessToken",
    refreshToken: "SBS.refreshToken",
    accountInfoId: "SBS.accountInfoId",
    accountGroupInfoId: "SBS.accountGroupInfoId",
    roleId: "SBS.roleId",
    organizationInfoId: "SBS.organizationInfoId",
    username: "SBS.username",
    displayname: "SBS.displayname",
    rememberLogin: "SBS.rememberLogin",
    authenticated: "SBS.authenticated",
    logoDefault: "SBS.logoDefault",
    keycloakSetting: "SBS.keycloakSetting",
    uiLanguage: "SBS.uiLanguage",
};

@Injectable({ providedIn: "root" })
export class AppStorageService {
    private _rememberLogin: boolean = false;

    constructor() {
        this._rememberLogin = this.remember;
    }
    // -----------------------------------------------------------------------------------------------------
    // @ Clear storage
    // -----------------------------------------------------------------------------------------------------

    /**
     * Getter for system id
     */
    get systemId(): number {
        return appStorageKeys.system_id;
    }

    /**
     * Getter for hardware info
     */
    get hardwareInfo(): string {
        return window.navigator.userAgent;
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Clear storage
    // -----------------------------------------------------------------------------------------------------
    public clearStorage() {
        localStorage.clear();
        sessionStorage.clear();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Get/set auth
    // -----------------------------------------------------------------------------------------------------
    /**
     * Setter for authenticated
     */
    set authenticated(val: boolean) {
        sessionStorage.setItem(appStorageKeys.authenticated, val.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.authenticated, val.toString());
        }
    }

    /**
     * Getter for authenticated
     */
    get authenticated(): boolean {
        const value = localStorage.getItem(appStorageKeys.authenticated) ?? sessionStorage.getItem(appStorageKeys.authenticated);
        return value === "true";
    }

    /**
     * Setter for remember login
     */
    set remember(val: boolean) {
        this._rememberLogin = val;

        sessionStorage.setItem(appStorageKeys.rememberLogin, val.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.rememberLogin, val.toString());
        }
    }

    /**
     * Getter for remember login
     */
    get remember(): boolean {
        const value = localStorage.getItem(appStorageKeys.rememberLogin) ?? sessionStorage.getItem(appStorageKeys.rememberLogin);
        return value === "true";
    }

    /**
     * Setter for access token
     */
    set accessToken(token: string) {
        sessionStorage.setItem(appStorageKeys.accessToken, token);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.accessToken, token);
        }
    }

    /**
     * Getter for access token
     */
    get accessToken(): string {
        return localStorage.getItem(appStorageKeys.accessToken) ?? sessionStorage.getItem(appStorageKeys.accessToken) ?? "";
    }

    /**
     * Setter for access refresh token
     */
    set refreshToken(token: string) {
        sessionStorage.setItem(appStorageKeys.refreshToken, token);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.refreshToken, token);
        }
    }

    /**
     * Getter for access refresh token
     */
    get refreshToken(): string {
        // Kiểm tra trong localStorage, nếu không có thì kiểm tra sessionStorage
        return localStorage.getItem(appStorageKeys.refreshToken) ?? sessionStorage.getItem(appStorageKeys.refreshToken) ?? ""; // Nếu không tìm thấy trong cả hai, trả về chuỗi rỗng
    }

    /**
     * Setter for account info Id
     */
    set accountInfoId(id: number) {
        sessionStorage.setItem(appStorageKeys.accountInfoId, id.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.accountInfoId, id.toString());
        }
    }

    /**
     * Getter for account info Id
     */
    get accountInfoId(): number {
        return +(localStorage.getItem(appStorageKeys.accountInfoId) ?? sessionStorage.getItem(appStorageKeys.accountInfoId) ?? "0");
    }

    /**
     * Setter for account group info Id
     */
    set accountGroupInfoId(id: number) {
        sessionStorage.setItem(appStorageKeys.accountGroupInfoId, id.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.accountGroupInfoId, id.toString());
        }
    }

    /**
     * Getter for account group info Id
     */
    get accountGroupInfoId(): number {
        return +(localStorage.getItem(appStorageKeys.accountGroupInfoId) ?? sessionStorage.getItem(appStorageKeys.accountGroupInfoId) ?? "0");
    }

    /**
     * Setter for role Id
     */
    set roleId(id: number) {
        sessionStorage.setItem(appStorageKeys.roleId, id.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.roleId, id.toString());
        }
    }

    /**
     * Getter for role Id
     */
    get roleId(): number {
        return +(localStorage.getItem(appStorageKeys.roleId) ?? sessionStorage.getItem(appStorageKeys.roleId) ?? "0");
    }

    /**
     * Setter for organization info Id
     */
    set organizationInfoId(id: number) {
        sessionStorage.setItem(appStorageKeys.organizationInfoId, id.toString());
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.organizationInfoId, id.toString());
        }
    }

    /**
     * Getter for organization info Id
     */
    get organizationInfoId(): number {
        return +(localStorage.getItem(appStorageKeys.organizationInfoId) ?? sessionStorage.getItem(appStorageKeys.organizationInfoId) ?? "0");
    }

    /**
     * Setter for username
     */
    set username(username: string) {
        sessionStorage.setItem(appStorageKeys.username, username);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.username, username);
        }
    }

    /**
     * Getter for username
     */
    get username(): string {
        // Kiểm tra trong localStorage, nếu không có thì kiểm tra sessionStorage
        return localStorage.getItem(appStorageKeys.username) ?? sessionStorage.getItem(appStorageKeys.username) ?? ""; // Trả về chuỗi rỗng nếu không tìm thấy trong cả hai
    }

    /**
     * Setter for displayname
     */
    set displayname(displayname: string) {
        sessionStorage.setItem(appStorageKeys.displayname, displayname);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.displayname, displayname);
        }
    }

    /**
     * Getter for displayname
     */
    get displayname(): string {
        // Kiểm tra trong localStorage, nếu không có thì kiểm tra sessionStorage
        return localStorage.getItem(appStorageKeys.displayname) ?? sessionStorage.getItem(appStorageKeys.displayname) ?? ""; // Trả về chuỗi rỗng nếu không tìm thấy trong cả hai
    }

    /**
     * Setter for logoDefault
     */
    set logoDefault(logo: string) {
        sessionStorage.setItem(appStorageKeys.logoDefault, logo);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.logoDefault, logo);
        }
    }

    /**
     * Getter for logoDefault
     */
    get logoDefault(): string {
        // Kiểm tra trong localStorage, nếu không có thì kiểm tra sessionStorage
        return localStorage.getItem(appStorageKeys.logoDefault) ?? sessionStorage.getItem(appStorageKeys.logoDefault) ?? ""; // Trả về chuỗi rỗng nếu không tìm thấy trong cả hai
    }
    /**
     * Setter for keycloakSetting
     */
    set keycloakSetting(setting: KeyCloakSetting) {
        const encrypted = CryptoHelper.encrypt(JSON.stringify(setting));
        sessionStorage.setItem(appStorageKeys.keycloakSetting, encrypted);
        if (this._rememberLogin) {
            localStorage.setItem(appStorageKeys.keycloakSetting, encrypted);
        }
    }

    /**
     * Getter for keycloakSetting
     */
    get keycloakSetting(): KeyCloakSetting | null {
        const encrypted = localStorage.getItem(appStorageKeys.keycloakSetting) ?? sessionStorage.getItem(appStorageKeys.keycloakSetting);
        if (!encrypted) return null;
        const decrypted = CryptoHelper.decrypt(encrypted);
        return decrypted ? (JSON.parse(decrypted) as KeyCloakSetting) : null;
    }

    /**
     * Setter for UI language
     */
    set uiLanguage(lang: string) {
        if (!lang) {
            return;
        }
        localStorage.setItem(appStorageKeys.uiLanguage, lang);
    }

    /**
     * Getter for UI language
     */
    get uiLanguage(): string {
        return localStorage.getItem(appStorageKeys.uiLanguage) ?? "en";
    }
}
