import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { BehaviorSubject, Observable } from "rxjs";
import { ConfigService } from "app/core/configs/config.service";
import { LoggerService } from "app/core/services/logger/logger.service";
import { NotificationService } from "app/core/services/notification/notification.service";
import { APIResponse } from "app/core/domains/response-metadata/APIResponse.model";
import {
    OrganizationAuditLog,
    OrganizationConfig,
    OrganizationContact,
    OrganizationExtraInfo,
    OrganizationFeatureFlag,
    OrganizationInfo,
    OrganizationPlan,
    OrganizationPlanLog,
    PlanConfig,
} from "app/core/domains/organization-management/organization.model";
import { eNotificationType } from "app/core/utilities/notification.helper";

@Injectable({ providedIn: "root" })
export class OrganizationService {
    private _organizations: BehaviorSubject<OrganizationInfo[]> = new BehaviorSubject<OrganizationInfo[]>([]);
    private _apiBaseUrl: string = "";

    constructor(
        private configService: ConfigService,
        private loggerService: LoggerService,
        private httpClient: HttpClient,
        private notificationService: NotificationService,
    ) {
        const config = this.configService.getAPIConfig();
        if (config && config.organization_management_api) {
            this._apiBaseUrl = config.organization_management_api;
        } else {
            this.loggerService.error("Cấu hình organization_management_api không hợp lệ", { config });
        }
    }

    get organizations$(): Observable<OrganizationInfo[]> {
        return this._organizations.asObservable();
    }

    getOrganizations(): Observable<OrganizationInfo[]> {
        const url = `${this._apiBaseUrl}/api/Organization/GetAllOrganizations`;

        return new Observable<OrganizationInfo[]>((observer) => {
            this.httpClient.get<APIResponse<OrganizationInfo[]>>(url).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    const organizations = (resp.Data ?? []).map((o: any) => this._hydrateOrg(o));

                    this._organizations.next(organizations);
                    observer.next(organizations);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy danh sách tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }
    getOrganizationById(organizationInfoId: number): Observable<OrganizationInfo | null> {
        const url = `${this._apiBaseUrl}/api/Organization/GetOrganizationById`;

        return new Observable<OrganizationInfo | null>((observer) => {
            this.httpClient.get<APIResponse<OrganizationInfo>>(url, {
                params: {
                    id: organizationInfoId,
                },
            }).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(
                            resp.Metadata.Code,
                            eNotificationType.ERROR
                        );

                        observer.error(resp.Metadata.Message);
                        return;
                    }

                    const organization = resp.Data
                        ? this._hydrateOrg(resp.Data)
                        : null;

                    observer.next(organization);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy thông tin tổ chức thất bại", {
                        organizationInfoId,
                        error,
                    });

                    observer.error(error);
                },
            });
        });
    }

    private _hydrateOrg(o: any): OrganizationInfo {
        const org = Object.assign(new OrganizationInfo(), o);
        if (org.CreatedAt) org.CreatedAt = org.parseLocalIso(org.CreatedAt as any);
        if (org.UpdatedAt) org.UpdatedAt = org.parseLocalIso(org.UpdatedAt as any);
        org.OrganizationExtraInfos = (o.OrganizationExtraInfos ?? []).map((e: any) => Object.assign(new OrganizationExtraInfo(), e));
        org.OrganizationPlans = (o.OrganizationPlans ?? []).map((p: any) => {
            const plan = Object.assign(new OrganizationPlan(), p);
            if (plan.PlanStartedAt) plan.PlanStartedAt = org.parseLocalIso(plan.PlanStartedAt as any);
            if (plan.PlanExpiresAt) plan.PlanExpiresAt = org.parseLocalIso(plan.PlanExpiresAt as any);
            return plan;
        });
        org.OrganizationContacts = (o.OrganizationContacts ?? []).map((c: any) => Object.assign(new OrganizationContact(), c));
        org.OrganizationFeatures = (o.OrganizationFeatures ?? []).map((f: any) => Object.assign(new OrganizationFeatureFlag(), f));
        org.OrganizationConfigs = o.OrganizationConfigs ? Object.assign(new OrganizationConfig(), o.OrganizationConfigs) : null;
        org.populate();
        return org;
    }

    createOrganization(org: OrganizationInfo): Observable<OrganizationInfo> {
        const url = `${this._apiBaseUrl}/api/Organization/CreateOrganization`;
        return new Observable<OrganizationInfo>((observer) => {
            this.httpClient.post<APIResponse<OrganizationInfo>>(url, org).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    const result = this._hydrateOrg(resp.Data ?? {});

                    const list = this._organizations.getValue();
                    list.push(result);
                    this._organizations.next([...list]);

                    observer.next(result);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Tạo tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    updateOrganization(org: OrganizationInfo): Observable<OrganizationInfo> {
        const url = `${this._apiBaseUrl}/api/Organization/UpdateOrganization`;
        return new Observable<OrganizationInfo>((observer) => {
            this.httpClient.put<APIResponse<OrganizationInfo>>(url, org).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    const result = this._hydrateOrg(resp.Data ?? {});

                    const list = this._organizations.getValue();
                    const idx = list.findIndex((x) => x.OrganizationInfoId === result.OrganizationInfoId);
                    if (idx >= 0) list[idx] = result;
                    this._organizations.next([...list]);

                    observer.next(result);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    changeOrganizationStatus(org: OrganizationInfo): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/ChangeOrganizationStatus`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, org).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Thay đổi trạng thái tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    updateOrganizationPlan(plan: OrganizationPlan): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/UpdateOrganizationPlan`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, plan).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật plan tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    updateFeatureFlags(organizationInfoId: number, features: OrganizationFeatureFlag[]): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/UpdateFeatureFlags?organizationInfoId=${organizationInfoId}`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, features).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật feature flags thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    getAuditLogs(organizationInfoId: number, page: number = 1, pageSize: number = 50): Observable<OrganizationAuditLog[]> {
        const url = `${this._apiBaseUrl}/api/Organization/GetAuditLogs?id=${organizationInfoId}&page=${page}&pageSize=${pageSize}`;
        return new Observable<OrganizationAuditLog[]>((observer) => {
            this.httpClient.get<APIResponse<OrganizationAuditLog[]>>(url).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    const logs = (resp.Data ?? []).map((l: any) => {
                        const log = Object.assign(new OrganizationAuditLog(), l);
                        if (log.CreatedAt) log.CreatedAt = new Date(log.CreatedAt);
                        return log;
                    });
                    observer.next(logs);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy audit logs thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    getPlanConfigs(): Observable<PlanConfig[]> {
        const url = `${this._apiBaseUrl}/api/Organization/GetPlanConfigs`;
        return new Observable<PlanConfig[]>((observer) => {
            this.httpClient.get<APIResponse<PlanConfig[]>>(url).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next((resp.Data ?? []).map((p: any) => Object.assign(new PlanConfig(), p)));
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy plan configs thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    getPlanLogs(organizationInfoId: number, page: number = 1, pageSize: number = 50): Observable<OrganizationPlanLog[]> {
        const url = `${this._apiBaseUrl}/api/Organization/GetPlanLogs?id=${organizationInfoId}&page=${page}&pageSize=${pageSize}`;
        return new Observable<OrganizationPlanLog[]>((observer) => {
            this.httpClient.get<APIResponse<OrganizationPlanLog[]>>(url).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    const logs = (resp.Data ?? []).map((l: any) => {
                        const log = Object.assign(new OrganizationPlanLog(), l);
                        if (log.EffectiveDate) log.EffectiveDate = new Date(log.EffectiveDate);
                        if (log.ExpiryDate) log.ExpiryDate = new Date(log.ExpiryDate);
                        if (log.CreatedAt) log.CreatedAt = new Date(log.CreatedAt);
                        return log;
                    });
                    observer.next(logs);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lấy plan logs thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    updateOperationConfig(config: OrganizationConfig): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/UpdateOperationConfig`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, config).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật cấu hình vận hành thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    updateExtraInfo(organizationInfoId: number, extraInfos: OrganizationExtraInfo[]): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/UpdateExtraInfo?organizationInfoId=${organizationInfoId}`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, extraInfos).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Cập nhật extra info thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    uploadLogo(organizationInfoId: number, base64: string, fileName: string): Observable<string> {
        const url = `${this._apiBaseUrl}/api/Organization/UploadOrganizationLogo?organizationInfoId=${organizationInfoId}`;
        return new Observable<string>((observer) => {
            this.httpClient.post<APIResponse<string>>(url, { Base64: base64, FileName: fileName }).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    observer.next(resp.Data ?? "");
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Upload logo thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    archiveOrganization(organizationInfoId: number): Observable<boolean> {
        const url = `${this._apiBaseUrl}/api/Organization/ArchiveOrganization?id=${organizationInfoId}`;
        return new Observable<boolean>((observer) => {
            this.httpClient.post<APIResponse<boolean>>(url, null).subscribe({
                next: (resp) => {
                    if (resp.Metadata.Code !== "GEN-0") {
                        this.notificationService.showNotificationByErrorCode(resp.Metadata.Code, eNotificationType.ERROR);
                        observer.error(resp.Metadata.Message);
                        return;
                    }
                    const list = this._organizations.getValue().filter((x) => x.OrganizationInfoId !== organizationInfoId);
                    this._organizations.next(list);
                    observer.next(true);
                    observer.complete();
                },
                error: (error) => {
                    this.loggerService.error("Lưu trữ tổ chức thất bại", { error });
                    observer.error(error);
                },
            });
        });
    }

    getLogoUrl(relativePath: string): string {
        return `${this._apiBaseUrl}/api/Organization/GetOrganizationLogo?path=${encodeURIComponent(relativePath)}`;
    }
}
