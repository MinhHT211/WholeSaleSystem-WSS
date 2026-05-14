import { Navigation } from "app/core/services/navigation/navigation.types";
import { catchError, defer, from, map, Observable, of, ReplaySubject, switchMap, tap, throwError } from "rxjs";

import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { AuthService } from "app/core/auth/auth.service";
import { ConfigService } from "app/core/configs/config.service";
import { LoggerService } from "app/core/services/logger/logger.service";
import { FuseNavigationItem } from "@fuse/components/navigation";
import { cloneDeep } from "lodash";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { AccountGroupSystemRole } from "app/core/domains/account-management/privilege/role/account-group-system-role.model";
import { SystemGroupFunction } from "app/core/domains/account-management/privilege/function/system-group-function.model";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import { NotificationService } from "../notification/notification.service";
import { eNotificationType } from "app/core/utilities/notification.helper";

@Injectable({ providedIn: "root" })
export class NavigationService {
    private _navigation: ReplaySubject<Navigation> = new ReplaySubject<Navigation>(1);
    private _sysGroupFuncMap: Map<number, boolean> = new Map<number, boolean>();
    private _sysFuncMap: Map<number, boolean> = new Map<number, boolean>();
    private _updatePermissionSysFuncs: number[] = [];
    private _apiBaseUrl: string = "";

    /**
     * Constructor
     */
    constructor(
        private configService: ConfigService,
        private storageService: AppStorageService,
        private authService: AuthService,
        private loggerService: LoggerService,
        private httpClient: HttpClient,
        private notificationService: NotificationService,
    ) {
        const config = this.configService.getAPIConfig();
        if (config && config.account_management_api) {
            this._apiBaseUrl = config.account_management_api;
        } else {
            const errorMessage = "Cấu hình account_management_api không hợp lệ";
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
     * Getter for navigation
     */
    get navigation$(): Observable<Navigation> {
        return this._navigation.asObservable();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Get all navigation data
     */
    get(): Observable<Navigation> {
        const url = `${this._apiBaseUrl}/api/Privilege/GetFunctionsForAccount/${this.storageService.accountInfoId}`;
        const allowedRoutePrefixes = ["/management/account-group", "/management/account"];
        const logoutNavigationItem: FuseNavigationItem = {
            id: "sign-out",
            title: "Đăng xuất",
            type: "basic",
            icon: "heroicons_outline:arrow-right-on-rectangle",
            link: "/sign-out",
        };

        // (tuỳ chọn) clear map để tránh lưu dư dữ liệu giữa các lần gọi
        this._sysGroupFuncMap.clear();
        this._sysFuncMap.clear();

        return new Observable((observer) => {
            var request = this.httpClient.get<APIResponse<SystemGroupFunction[]>>(url);
            request.subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code != "GEN-0") {
                        this.loggerService.error("Lấy dữ liệu điều hướng lỗi hệ thống:", {
                            accountInfoId: this.storageService.accountInfoId
                        });

                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                    } else {
                        const systemGroupFunctions = resp.Data;
                        var defaultNavigation: FuseNavigationItem[] = [];

                        systemGroupFunctions.forEach((groupFunctions) => {
                            const funcs = groupFunctions.SystemFunctions ?? [];
                            if (funcs.length === 0) return;

                            const navGroupItem: FuseNavigationItem = {
                                id: String(groupFunctions.SystemGroupFunctionId),
                                title: groupFunctions.Name,
                                subtitle: groupFunctions.Description,
                                type: "group",
                                icon: groupFunctions.Icon,
                                children: [],
                            };

                            this._sysGroupFuncMap.set(groupFunctions.SystemGroupFunctionId, true);

                            funcs.forEach((systemFunction) => {
                                const route = (systemFunction.Route ?? "").toLowerCase();
                                const isAllowedRoute = allowedRoutePrefixes.some((prefix) => route.startsWith(prefix));

                                if (!isAllowedRoute) {
                                    return;
                                }

                                this._sysFuncMap.set(systemFunction.SystemFunctionId, true);

                                const navItem: FuseNavigationItem = {
                                    id: String(systemFunction.SystemFunctionId),
                                    title: systemFunction.Name,
                                    type: "basic",
                                    icon: systemFunction.Icon,
                                    link: systemFunction.Route,
                                };

                                navGroupItem.children!.push(navItem);
                            });

                            if (navGroupItem.children && navGroupItem.children.length > 0) {
                                defaultNavigation.push(navGroupItem);
                            }
                        });

                        const nav: Navigation = {
                            compact: cloneDeep(defaultNavigation),
                            default: cloneDeep(defaultNavigation),
                            futuristic: cloneDeep(defaultNavigation),
                            horizontal: cloneDeep(defaultNavigation),
                        };

                        nav.compact.push(cloneDeep(logoutNavigationItem));
                        nav.default.push(cloneDeep(logoutNavigationItem));
                        nav.futuristic.push(cloneDeep(logoutNavigationItem));
                        nav.horizontal.push(cloneDeep(logoutNavigationItem));

                        this._navigation.next(nav);
                        observer.next(nav);
                        observer.complete();
                    }
                },
                error: (error) => {
                    this.loggerService.error("Lấy dữ liệu điều hướng lỗi hệ thống:", {
                        systemId: this.storageService.systemId,
                        error: error,
                    });
                    observer.error(error);
                },
                complete: () => {
                    observer.complete();
                },
            });
        });
    }
}
