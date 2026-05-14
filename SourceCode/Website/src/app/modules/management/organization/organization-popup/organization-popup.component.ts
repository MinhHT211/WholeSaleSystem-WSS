import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { TranslocoService } from "@jsverse/transloco";
import { OrganizationAuditLog, OrganizationConfig, OrganizationContact, OrganizationFeatureFlag, OrganizationInfo, OrganizationPlan, OrganizationPlanLog, PlanConfig } from "app/core/domains/organization-management/organization.model";
import { eContactType } from "app/core/enums/organization-management/enum-contact-type.enum";
import { eFeatureKey } from "app/core/enums/organization-management/enum-feature-key.enum";
import { eOrgAuditActionCode } from "app/core/enums/organization-management/enum-org-audit-action-code.enum";
import { eOrganizationPlanType } from "app/core/enums/organization-management/enum-organization-plan-type.enum";
import { eOrganizationStatus } from "app/core/enums/organization-management/enum-organization-status.enum";
import { eOrganizationType } from "app/core/enums/organization-management/enum-organization-type.enum";
import { ePlanActionType } from "app/core/enums/organization-management/enum-plan-action-type.enum";
import { OrganizationService } from "app/core/services/organization-management/organization.service";
import { NotificationService } from "app/core/services/notification/notification.service";
import { SharedModule } from "app/shared/shared.module";
import { Subject, forkJoin, filter, finalize, switchMap, takeUntil, of } from "rxjs";
import { OrganizationSystemService } from "../services/organization-system.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { eRole } from "app/core/enums/account-management/enum-role.enum";

interface FeatureFlagUI extends OrganizationFeatureFlag {
    label: string;
    description: string;
}

@Component({
    selector: "organization-popup",
    templateUrl: "./organization-popup.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule],
})
export class OrganizationPopupComponent implements OnInit, OnDestroy {
    public visibilityFlag: boolean = false;
    public loadingVisible: boolean = false;
    public isEditMode: boolean = false;
    public activeTab: string = "info";
    public isAdminOfOrganization = false;
    public orgForm: OrganizationInfo = new OrganizationInfo();
    public planForm: OrganizationPlan = new OrganizationPlan();
    public hasPlan: boolean = false;
    public featureFlags: FeatureFlagUI[] = [];
    public contacts: OrganizationContact[] = [];
    public statusReason: string = "";
    public errors: Record<string, string> = {};
    // Logo upload
    public logoPreviewUrl: string | null = null;
    private _logoBase64: string = "";
    private _logoFileName: string = "";

    private _originalStatusId: eOrganizationStatus = eOrganizationStatus.Active;

    // Contact dialog
    public showContactDialog: boolean = false;
    public editingContact: OrganizationContact = new OrganizationContact();
    public isEditContactMode: boolean = false;
    public contactErrors: Record<string, string> = {};

    // Plan detail dialog
    public showPlanDetailDialog: boolean = false;
    public planDetailForm: OrganizationPlan = new OrganizationPlan();
    public planDetailLogs: OrganizationPlanLog[] = [];
    public planDetailLoading: boolean = false;
    private _planConfigs: PlanConfig[] = [];
    private _currentPlanDurationDays: number = 0;

    // Operational config
    public opConfig = {
        startTime: null as Date | null,
        endTime: null as Date | null,
        workingDays: [1, 2, 3, 4, 5, 6],
        alertBatteryLow: "Warning",
        alertCameraDisconnect: "Warning",
        alertRobotOffline: "Critical",
        alertIntrusion: "Critical",
        alertRecipientsRaw: null as string | null,
        alertRecipientsMap: null as Record<string, { roles: string[]; emails: string[] }> | null,
    };

    // Usage stats (populated from extras if available)
    public currentUsage = { robots: 0, users: 0, sites: 0, zones: 0 };

    // Audit log
    public auditLogs: OrganizationAuditLog[] = [];
    public auditLogsLoading: boolean = false;

    public readonly tabs = [
        { key: "info", labelKey: "organization-system.tab-info" },
        { key: "plan", labelKey: "organization-system.tab-plan" },
        { key: "features", labelKey: "organization-system.tab-features" },
        { key: "op-config", labelKey: "organization-system.tab-op-config" },
        { key: "contact", labelKey: "organization-system.tab-contact" },
        { key: "audit-log", labelKey: "organization-system.tab-audit-log" },
    ];

    public typeOptions: { value: number; text: string }[] = [];
    public statusOptions: { value: number; text: string }[] = [];
    public planTypeOptions: { value: number; text: string }[] = [];
    public alertLevelOptions: { value: string; text: string }[] = [];
    public contactTypeOptions: { value: number; text: string }[] = [];
    public workingDayOptions: { value: number; label: string }[] = [];
    public readonly recipientRoleOptions = [
        { value: eRole[eRole.Admin], label: "Org Admin" },
        { value: eRole[eRole.Operator], label: "Operator" },
    ];

    get needsReason(): boolean {
        return this.orgForm.OrganizationStatusId === eOrganizationStatus.Suspended || this.orgForm.OrganizationStatusId === eOrganizationStatus.Deactivated;
    }

    private _featureMeta: { key: number; label: string; description: string }[] = [];
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _organizationService: OrganizationService,
        private _orgSystemService: OrganizationSystemService,
        private _notificationService: NotificationService,
        private appStorageService: AppStorageService
    ) { }

    ngOnInit(): void {
        this._buildSelectOptions();
        this.isAdminOfOrganization = this.appStorageService.roleId === eRole.Admin && this.appStorageService.organizationInfoId !== 0;

        this._featureMeta = [
            { key: eFeatureKey.LiveView, label: this._translocoService.translate("organization-system.feature-live-view"), description: this._translocoService.translate("organization-system.feature-live-view-desc") },
            { key: eFeatureKey.MultiRobot, label: this._translocoService.translate("organization-system.feature-multi-robot"), description: this._translocoService.translate("organization-system.feature-multi-robot-desc") },
            { key: eFeatureKey.VideoPlayback, label: this._translocoService.translate("organization-system.feature-video-playback"), description: this._translocoService.translate("organization-system.feature-video-playback-desc") },
            { key: eFeatureKey.ReportExport, label: this._translocoService.translate("organization-system.feature-report-export"), description: this._translocoService.translate("organization-system.feature-report-export-desc") },
            { key: eFeatureKey.AiDetection, label: this._translocoService.translate("organization-system.feature-ai-detection"), description: this._translocoService.translate("organization-system.feature-ai-detection-desc") },
            { key: eFeatureKey.NotificationSMS, label: this._translocoService.translate("organization-system.feature-notif-sms"), description: this._translocoService.translate("organization-system.feature-notif-sms-desc") },
            { key: eFeatureKey.PTZControl, label: this._translocoService.translate("organization-system.feature-ptz"), description: this._translocoService.translate("organization-system.feature-ptz-desc") },
            { key: eFeatureKey.NotificationZalo, label: this._translocoService.translate("organization-system.feature-notif-zalo"), description: this._translocoService.translate("organization-system.feature-notif-zalo-desc") },
            { key: eFeatureKey.MissionScheduling, label: this._translocoService.translate("organization-system.feature-mission"), description: this._translocoService.translate("organization-system.feature-mission-desc") },
        ];

        this._orgSystemService.popupVisibilityEvent$
            .pipe(
                filter((v) => v !== null),
                takeUntil(this._unsubscribeAll),
            )
            .subscribe((visible) => {
                this.visibilityFlag = visible;
                this._changeDetectorRef.detectChanges();
            });

        this._orgSystemService.getDisplayOrgEvent$
            .pipe(
                filter((v) => v !== null),
                takeUntil(this._unsubscribeAll),
            )
            .subscribe((org) => {
                this._loadOrg(org);
                this._changeDetectorRef.detectChanges();
            });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // ---- Helpers ----

    getContactTypeName(typeId: number): string {
        return this.contactTypeOptions.find((o) => o.value === typeId)?.text ?? "Khác";
    }

    getPlanBadgeText(): string {
        switch (this.planForm.OrganizationPlanTypeId) {
            case eOrganizationPlanType.Standard:
                return "Tiêu chuẩn";
            case eOrganizationPlanType.Professional:
                return "Nâng cao";
            case eOrganizationPlanType.Enterprise:
                return "Doanh nghiệp";
            default:
                return "-";
        }
    }

    getPlanBadgeStyle(): string {
        switch (this.planForm.OrganizationPlanTypeId) {
            case eOrganizationPlanType.Standard:
                return "border border-gray-400 text-gray-600 bg-gray-50";
            case eOrganizationPlanType.Professional:
                return "border border-blue-500 text-blue-700 bg-blue-50";
            case eOrganizationPlanType.Enterprise:
                return "border border-green-600 text-green-700 bg-green-50";
            default:
                return "";
        }
    }

    getUsagePercent(current: number, max: number): number {
        if (!max || max <= 0) return 0;
        return Math.min(100, Math.round((current / max) * 100));
    }

    isWorkingDay(day: number): boolean {
        return this.opConfig.workingDays.includes(day);
    }

    toggleWorkingDay(day: number): void {
        const idx = this.opConfig.workingDays.indexOf(day);
        if (idx >= 0) {
            this.opConfig.workingDays.splice(idx, 1);
        } else {
            this.opConfig.workingDays.push(day);
        }
        this._changeDetectorRef.detectChanges();
    }

    // ---- Plan detail dialog ----

    openPlanDetail(): void {
        this.planDetailForm = { ...this.planForm } as OrganizationPlan;
        this.planDetailLogs = [];
        this.showPlanDetailDialog = true;
        this._changeDetectorRef.detectChanges();

        if (this._planConfigs.length === 0) {
            this._organizationService
                .getPlanConfigs()
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: (configs) => {
                        this._planConfigs = configs;
                        if (this.planDetailForm.MaxRobots === 0) {
                            this.onPlanDetailTypeChange(this.planDetailForm.OrganizationPlanTypeId);
                        }
                        this._changeDetectorRef.detectChanges();
                    },
                });
        } else if (this.planDetailForm.MaxRobots === 0) {
            this.onPlanDetailTypeChange(this.planDetailForm.OrganizationPlanTypeId);
        }

        if (this.orgForm.OrganizationInfoId > 0) {
            this._organizationService
                .getPlanLogs(this.orgForm.OrganizationInfoId)
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: (logs) => {
                        this.planDetailLogs = logs;
                        this._changeDetectorRef.detectChanges();
                    },
                });
        }
    }

    closePlanDetail(): void {
        this.showPlanDetailDialog = false;
        this._changeDetectorRef.detectChanges();
    }

    onPlanDetailTypeChange(planTypeId: number): void {
        const config = this._planConfigs.find((c) => c.PlanTypeId === planTypeId);
        if (!config) return;
        this.planDetailForm.MaxRobots = config.MaxRobots;
        this.planDetailForm.MaxSites = config.MaxSites;
        this.planDetailForm.MaxUsers = config.MaxUsers;
        this.planDetailForm.MaxZones = config.MaxZones;
        this.planDetailForm.EventRetentionDays = config.EventRetentionDays;
        this.planDetailForm.AlertRetentionDays = config.AlertRetentionDays;
        this.planDetailForm.LogRetentionDays = config.LogRetentionDays;
        this.planDetailForm.VideoRetentionDays = config.VideoRetentionDays;
        this._currentPlanDurationDays = config.DurationDays;
        if (config.DurationDays > 0) {
            this._applyDuration();
        }
        this._changeDetectorRef.detectChanges();
    }

    onPlanDetailStartDateChange(value: Date): void {
        if (!value || this._currentPlanDurationDays <= 0) return;
        this.planDetailForm.PlanStartedAt = value;
        this._applyDuration();
        this._changeDetectorRef.detectChanges();
    }

    private _applyDuration(): void {
        const start = new Date(this.planDetailForm.PlanStartedAt);
        start.setDate(start.getDate() + this._currentPlanDurationDays);
        this.planDetailForm.PlanExpiresAt = start;
    }

    savePlanDetail(): void {
        // Add mode: org chưa tồn tại, chỉ cập nhật local state; plan sẽ được gửi kèm khi save org
        if (!this.isEditMode) {
            this.planForm = { ...this.planDetailForm } as OrganizationPlan;
            this.hasPlan = true;
            this.showPlanDetailDialog = false;
            this._changeDetectorRef.detectChanges();
            return;
        }

        const currentType = this.planForm.OrganizationPlanTypeId;
        const newType = this.planDetailForm.OrganizationPlanTypeId;
        const actionTypeId = newType > currentType ? ePlanActionType.Upgrade : newType < currentType ? ePlanActionType.Downgrade : ePlanActionType.Renewal;
        const plan = { ...this.planDetailForm, OrganizationInfoId: this.orgForm.OrganizationInfoId, ActionTypeId: actionTypeId } as OrganizationPlan;
        this.planDetailLoading = true;
        this._changeDetectorRef.detectChanges();

        this._organizationService
            .updateOrganizationPlan(plan)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.planDetailLoading = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: () => {
                    this.planForm = { ...this.planDetailForm } as OrganizationPlan;
                    this.hasPlan = true;
                    this._notificationService.showNotificationBySuccessCode("organization-system.notification-plan-save-successfully");
                    this.showPlanDetailDialog = false;
                    this._changeDetectorRef.detectChanges();
                },
            });
    }

    getPlanDetailLimitWarning(): boolean {
        return this.planDetailForm.MaxRobots < this.currentUsage.robots || this.planDetailForm.MaxUsers < this.currentUsage.users || this.planDetailForm.MaxSites < this.currentUsage.sites || this.planDetailForm.MaxZones < this.currentUsage.zones;
    }

    getPlanActionText(actionTypeId: number): string {
        switch (actionTypeId) {
            case ePlanActionType.NewPurchase:
                return this._translocoService.translate("organization-system.plan-action-new-purchase");
            case ePlanActionType.Renewal:
                return this._translocoService.translate("organization-system.plan-action-renewal");
            case ePlanActionType.Upgrade:
                return this._translocoService.translate("organization-system.plan-action-upgrade");
            case ePlanActionType.Downgrade:
                return this._translocoService.translate("organization-system.plan-action-downgrade");
            default:
                return "-";
        }
    }

    getPlanTypeName(planTypeId: number): string {
        return this.planTypeOptions.find((o) => o.value === planTypeId)?.text ?? "-";
    }

    // Contact dialog

    openAddContact(): void {
        this.editingContact = new OrganizationContact();
        this.editingContact.ContactTypeId = eContactType.Primary;
        this.isEditContactMode = false;
        this.contactErrors = {};
        this.showContactDialog = true;
        this._changeDetectorRef.detectChanges();
    }

    openEditContact(contact: OrganizationContact): void {
        this.editingContact = { ...contact };
        this.isEditContactMode = true;
        this.contactErrors = {};
        this.showContactDialog = true;
        this._changeDetectorRef.detectChanges();
    }

    deleteContact(contact: OrganizationContact): void {
        this.contacts = this.contacts.filter((c) => c !== contact);
        this._changeDetectorRef.detectChanges();
    }

    saveContact(): void {
        this.contactErrors = {};
        if (!this.editingContact.FullName?.trim()) this.contactErrors["FullName"] = this._translocoService.translate("organization-system.validation-contact-name-required");
        if (!this.editingContact.Email?.trim()) this.contactErrors["Email"] = this._translocoService.translate("organization-system.validation-contact-email-required");
        else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.editingContact.Email)) this.contactErrors["Email"] = this._translocoService.translate("organization-system.validation-contact-email-format");
        if (Object.keys(this.contactErrors).length > 0) {
            this._changeDetectorRef.detectChanges();
            return;
        }
        if (this.isEditContactMode) {
            const idx = this.contacts.findIndex((c) => (c.OrganizationContactId !== 0 ? c.OrganizationContactId === this.editingContact.OrganizationContactId : c.FullName === this.editingContact.FullName && c.Email === this.editingContact.Email));
            if (idx >= 0) this.contacts[idx] = { ...this.editingContact };
        } else {
            this.contacts.push({ ...this.editingContact });
        }
        this.showContactDialog = false;
        this._changeDetectorRef.detectChanges();
    }

    cancelContact(): void {
        this.showContactDialog = false;
        this._changeDetectorRef.detectChanges();
    }

    // Logo upload

    onLogoSelected(event: Event): void {
        const input = event.target as HTMLInputElement;
        if (!input.files?.length) return;
        const file = input.files[0];
        this._logoFileName = file.name;
        input.value = "";
        const reader = new FileReader();
        reader.onload = (e) => {
            const dataUrl = e.target?.result as string;
            this._logoBase64 = dataUrl.split(",")[1] ?? "";
            this.logoPreviewUrl = dataUrl;
            this._changeDetectorRef.detectChanges();
        };
        reader.readAsDataURL(file);
    }

    onLogoLoadError(): void {
        this.logoPreviewUrl = null;
        this._changeDetectorRef.detectChanges();
    }

    clearLogo(): void {
        this.logoPreviewUrl = null;
        this._logoBase64 = "";
        this._logoFileName = "";
        this.orgForm.LogoUrl = "";
        this._changeDetectorRef.detectChanges();
    }

    // Tab

    selectTab(key: string): void {
        this.activeTab = key;
        if (key === "audit-log" && this.isEditMode && this.auditLogs.length === 0 && !this.auditLogsLoading) {
            this._loadAuditLogs();
        }
        this._changeDetectorRef.detectChanges();
    }

    getActionLabel(actionId: number): string {
        switch (actionId) {
            case eOrgAuditActionCode.CreateOrganization:
                return this._translocoService.translate("organization-system.audit-action-create");
            case eOrgAuditActionCode.UpdateProfile:
                return this._translocoService.translate("organization-system.audit-action-update-profile");
            case eOrgAuditActionCode.ChangeStatus:
                return this._translocoService.translate("organization-system.audit-action-change-status");
            case eOrgAuditActionCode.UpdatePlan:
                return this._translocoService.translate("organization-system.audit-action-update-plan");
            case eOrgAuditActionCode.UpdateFeatureFlag:
                return this._translocoService.translate("organization-system.audit-action-update-feature");
            case eOrgAuditActionCode.UpdateOperationConfig:
                return this._translocoService.translate("organization-system.audit-action-update-op-config");
            case eOrgAuditActionCode.ArchiveOrganization:
                return this._translocoService.translate("organization-system.audit-action-archive");
            case eOrgAuditActionCode.DataRetentionPurged:
                return this._translocoService.translate("organization-system.audit-action-data-purge");
            case eOrgAuditActionCode.UpdateExtraInfo:
                return this._translocoService.translate("organization-system.audit-action-update-extra");
            default:
                return "-";
        }
    }

    // Popup lifecycle

    onPopupHidden(): void {
        this._orgSystemService.setPopupVisibility(false);
    }

    cancel(): void {
        this._orgSystemService.setPopupVisibility(false);
    }

    save(): void {
        if (!this._validate()) return;

        const isCreate = !this.isEditMode;
        const payload = this.orgForm.shallowCopy();
        payload.setExtras();
        payload.OrganizationContacts = this.contacts.map((c) => ({ ...c }));

        const formatTime = (d: Date | null) => d ? `${String(d.getHours()).padStart(2, "0")}:${String(d.getMinutes()).padStart(2, "0")}` : null;
        const builtOpConfig = new OrganizationConfig();
        builtOpConfig.OperationStartTime = formatTime(this.opConfig.startTime);
        builtOpConfig.OperationEndTime = formatTime(this.opConfig.endTime);
        builtOpConfig.OperatingDays = this.opConfig.workingDays.join(",");
        builtOpConfig.DefaultSeverityMap = JSON.stringify({
            BatteryLow: this.opConfig.alertBatteryLow,
            CameraDisconnect: this.opConfig.alertCameraDisconnect,
            RobotOffline: this.opConfig.alertRobotOffline,
            Intrusion: this.opConfig.alertIntrusion,
        });
        builtOpConfig.DefaultAlertRecipients = this.opConfig.alertRecipientsRaw;

        // CREATE: nhét toàn bộ data vào payload để backend xử lý trong 1 transaction, không gọi sub-API riêng → không tạo audit log thừa
        if (isCreate) {
            payload.OrganizationPlans = [{ ...this.planForm } as OrganizationPlan];
            payload.OrganizationConfigs = builtOpConfig;
            payload.OrganizationFeatures = this.featureFlags.map(
                (f) =>
                    ({
                        OrganizationFeatureId: 0,
                        OrganizationInfoId: 0,
                        FeatureKeyId: f.FeatureKeyId,
                        IsEnabled: f.IsEnabled,
                    }) as OrganizationFeatureFlag,
            );
        }

        this.loadingVisible = true;
        this._changeDetectorRef.detectChanges();

        const save$ = isCreate
            ? this._organizationService.createOrganization(payload)
            : this._organizationService.updateOrganization(payload);

        save$
            .pipe(
                takeUntil(this._unsubscribeAll),
                switchMap((savedOrg) => {
                    const orgId = savedOrg.OrganizationInfoId;

                    // CREATE: mọi thứ đã được lưu qua payload, chỉ cần upload logo nếu có
                    // backend UploadOrganizationLogo tự lưu path vào extras → không tạo audit log thừa
                    if (isCreate) {
                        if (!this._logoBase64) return of(null);
                        return this._organizationService.uploadLogo(orgId, this._logoBase64, this._logoFileName);
                    }

                    // EDIT: gọi các sub-API để cập nhật từng phần
                    const features = this.featureFlags.map(
                        (f) =>
                            ({
                                OrganizationFeatureId: f.OrganizationFeatureId,
                                OrganizationInfoId: orgId,
                                FeatureKeyId: f.FeatureKeyId,
                                IsEnabled: f.IsEnabled,
                            }) as OrganizationFeatureFlag,
                    );

                    // Khi upload logo mới, backend tự lưu path → loại Logo khỏi updateExtraInfo để tránh ghi đè
                    const extraKeys = this._logoBase64 ? ["DisplayName", "Address"] : ["DisplayName", "Logo", "Address"];
                    const extras = payload.OrganizationExtraInfos.filter((e) => extraKeys.includes(e.InfoExtraKey)).map((e) => ({ ...e, OrganizationInfoId: orgId }));

                    const logoUpload$ = this._logoBase64 ? this._organizationService.uploadLogo(orgId, this._logoBase64, this._logoFileName) : of(null as string | null);

                    return logoUpload$.pipe(
                        switchMap(() => {
                            const calls: any[] = [this._organizationService.updateFeatureFlags(orgId, features), this._organizationService.updateExtraInfo(orgId, extras)];

                            builtOpConfig.OrganizationInfoId = orgId;
                            calls.push(this._organizationService.updateOperationConfig(builtOpConfig));

                            if (this.orgForm.OrganizationStatusId !== this._originalStatusId) {
                                const statusPayload = new OrganizationInfo();
                                statusPayload.OrganizationInfoId = orgId;
                                statusPayload.OrganizationStatusId = this.orgForm.OrganizationStatusId;
                                statusPayload.SuspendedReason = this.orgForm.OrganizationStatusId === eOrganizationStatus.Suspended ? this.statusReason : null;
                                statusPayload.DeactivatedReason = this.orgForm.OrganizationStatusId === eOrganizationStatus.Deactivated ? this.statusReason : null;
                                calls.push(this._organizationService.changeOrganizationStatus(statusPayload));
                            }

                            return forkJoin(calls);
                        }),
                    );
                }),
                finalize(() => {
                    this.loadingVisible = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: () => {
                    this._notificationService.showNotificationBySuccessCode("organization-system.notification-save-successfully");
                    this._organizationService.getOrganizations().pipe(takeUntil(this._unsubscribeAll)).subscribe();
                    this._orgSystemService.setPopupVisibility(false);
                },
            });
    }

    // ---- Private ----

    private _buildSelectOptions(): void {
        const t = (k: string) => this._translocoService.translate(k);

        this.typeOptions = [
            { value: eOrganizationType.Building, text: t("organization-system.type-building") },
            { value: eOrganizationType.Factory, text: t("organization-system.type-factory") },
            { value: eOrganizationType.Campus, text: t("organization-system.type-campus") },
            { value: eOrganizationType.Prison, text: t("organization-system.type-prison") },
            { value: eOrganizationType.Warehouse, text: t("organization-system.type-warehouse") },
            { value: eOrganizationType.Other, text: t("organization-system.type-other") },
        ];

        this.statusOptions = [
            { value: eOrganizationStatus.Active, text: t("organization-system.field-status-active") },
            { value: eOrganizationStatus.Suspended, text: t("organization-system.field-status-suspended") },
            { value: eOrganizationStatus.Deactivated, text: t("organization-system.field-status-deactivated") },
        ];

        this.planTypeOptions = [
            { value: eOrganizationPlanType.Standard, text: t("organization-system.plan-type-standard") },
            { value: eOrganizationPlanType.Professional, text: t("organization-system.plan-type-professional") },
            { value: eOrganizationPlanType.Enterprise, text: t("organization-system.plan-type-enterprise") },
        ];

        this.alertLevelOptions = [
            { value: "Info", text: t("organization-system.alert-level-info") },
            { value: "Warning", text: t("organization-system.alert-level-warning") },
            { value: "Critical", text: t("organization-system.alert-level-critical") },
        ];

        this.contactTypeOptions = [
            { value: eContactType.Primary, text: t("organization-system.contact-type-primary") },
            { value: eContactType.Secondary, text: t("organization-system.contact-type-secondary") },
            { value: eContactType.Technical, text: t("organization-system.contact-type-technical") },
            { value: eContactType.Other, text: t("organization-system.contact-type-other") },
        ];

        this.workingDayOptions = [
            { value: 1, label: t("organization-system.day-mon") },
            { value: 2, label: t("organization-system.day-tue") },
            { value: 3, label: t("organization-system.day-wed") },
            { value: 4, label: t("organization-system.day-thu") },
            { value: 5, label: t("organization-system.day-fri") },
            { value: 6, label: t("organization-system.day-sat") },
            { value: 0, label: t("organization-system.day-sun") },
        ];
    }

    private _loadOrg(org: OrganizationInfo): void {
        this.orgForm = org.shallowCopy();
        this.isEditMode = org.OrganizationInfoId > 0  ;
        this._originalStatusId = org.OrganizationStatusId;
        this.activeTab = "info";
        this.errors = {};
        this.statusReason = org.SuspendedReason ?? org.DeactivatedReason ?? "";

        // Plan
        const activePlan = org.getActivePlan();
        this.hasPlan = this.isEditMode && activePlan !== null;
        this.planForm = activePlan ? ({ ...activePlan } as OrganizationPlan) : new OrganizationPlan();
        if (!this.isEditMode) {
            this.planForm.PlanStartedAt = new Date();
            this.planForm.OrganizationPlanTypeId = eOrganizationPlanType.Standard;
        }

        // Feature flags
        this.featureFlags = this._featureMeta.map((meta) => {
            const existing = org.OrganizationFeatures?.find((f) => f.FeatureKeyId === meta.key);
            return {
                OrganizationFeatureId: existing?.OrganizationFeatureId ?? 0,
                OrganizationInfoId: org.OrganizationInfoId,
                FeatureKeyId: meta.key,
                IsEnabled: existing?.IsEnabled ?? true,
                label: meta.label,
                description: meta.description,
            } as FeatureFlagUI;
        });

        // Contacts
        this.contacts = (org.OrganizationContacts ?? []).map((c) => ({ ...c }));

        // Operational config from OrganizationConfigs
        const cfg = org.OrganizationConfigs;
        const parseTime = (str: string | null | undefined): Date | null => {
            if (!str) return null;
            const parts = str.split(":");
            const h = parseInt(parts[0]);
            const m = parseInt(parts[1] ?? "0");
            if (isNaN(h)) return null;
            return new Date(2000, 0, 1, h, isNaN(m) ? 0 : m);
        };
        const parseSeverity = (map: string | null | undefined, key: string, def: string): string => {
            if (!map) return def;
            try {
                return JSON.parse(map)[key] ?? def;
            } catch {
                return def;
            }
        };
        const recipientsMap = this._parseRecipients(cfg?.DefaultAlertRecipients ?? null) ?? {};
        if (!recipientsMap["Critical"]) recipientsMap["Critical"] = { roles: [eRole[eRole.Admin], eRole[eRole.Operator]], emails: [] };
        if (!recipientsMap["Warning"]) recipientsMap["Warning"] = { roles: [eRole[eRole.Operator]], emails: [] };
        this.opConfig = {
            startTime: parseTime(cfg?.OperationStartTime),
            endTime: parseTime(cfg?.OperationEndTime),
            workingDays: cfg?.OperatingDays
                ? cfg.OperatingDays.split(",")
                    .map(Number)
                    .filter((n) => !isNaN(n))
                : [1, 2, 3, 4, 5, 6],
            alertBatteryLow: parseSeverity(cfg?.DefaultSeverityMap, "BatteryLow", "Warning"),
            alertCameraDisconnect: parseSeverity(cfg?.DefaultSeverityMap, "CameraDisconnect", "Warning"),
            alertRobotOffline: parseSeverity(cfg?.DefaultSeverityMap, "RobotOffline", "Critical"),
            alertIntrusion: parseSeverity(cfg?.DefaultSeverityMap, "Intrusion", "Critical"),
            alertRecipientsRaw: JSON.stringify(recipientsMap),
            alertRecipientsMap: recipientsMap,
        };

        // Usage stats from extras
        const getExtra = (key: string, def: string) => org.OrganizationExtraInfos.find((e) => e.InfoExtraKey === key)?.InfoExtraValue ?? def;
        this.currentUsage = {
            robots: parseInt(getExtra("CurrentRobots", "0")) || 0,
            users: parseInt(getExtra("CurrentUsers", "0")) || 0,
            sites: parseInt(getExtra("CurrentSites", "0")) || 0,
            zones: parseInt(getExtra("CurrentZones", "0")) || 0,
        };

        this.auditLogs = [];

        // Logo
        this._logoBase64 = "";
        this._logoFileName = "";
        const logoPath = org.OrganizationExtraInfos.find((e) => e.InfoExtraKey === "Logo")?.InfoExtraValue ?? "";
        this.logoPreviewUrl = logoPath ? this._organizationService.getLogoUrl(logoPath) : null;
    }

    private _validate(): boolean {
        this.errors = {};
        const t = (k: string) => this._translocoService.translate(k);
        if (!this.orgForm.OrganizationName?.trim()) this.errors["OrganizationName"] = t("organization-system.validation-name-required");
        if (!this.isEditMode && !this.orgForm.OrganizationCode?.trim()) this.errors["OrganizationCode"] = t("organization-system.validation-code-required");
        if (this.isEditMode && this.needsReason && !this.statusReason.trim()) this.errors["StatusReason"] = t("organization-system.validation-reason-required");

        const hasPrimary = this.contacts.some((c) => c.ContactTypeId === eContactType.Primary);
        if (!hasPrimary) this.errors["PrimaryContact"] = t("organization-system.validation-primary-contact-required");

        if (!this.isEditMode && !this.hasPlan) this.errors["Plan"] = t("organization-system.validation-plan-required");

        if (this.errors["OrganizationName"] || this.errors["OrganizationCode"] || this.errors["StatusReason"]) this.activeTab = "info";
        else if (this.errors["PrimaryContact"]) this.activeTab = "contact";
        else if (this.errors["Plan"]) this.activeTab = "plan";

        this._changeDetectorRef.detectChanges();
        return Object.keys(this.errors).length === 0;
    }

    getLevelLabel(level: string): string {
        return this.alertLevelOptions.find((o) => o.value === level)?.text ?? level;
    }

    isRoleSelected(level: string, role: string): boolean {
        return this.opConfig.alertRecipientsMap?.[level]?.roles?.includes(role) ?? false;
    }

    toggleRecipientRole(level: string, role: string): void {
        if (!this.opConfig.alertRecipientsMap) {
            this.opConfig.alertRecipientsMap = {};
        }
        if (!this.opConfig.alertRecipientsMap[level]) {
            this.opConfig.alertRecipientsMap[level] = { roles: [], emails: [] };
        }
        const roles = this.opConfig.alertRecipientsMap[level].roles;
        const idx = roles.indexOf(role);
        if (idx >= 0) {
            roles.splice(idx, 1);
        } else {
            roles.push(role);
        }
        this.opConfig.alertRecipientsRaw = JSON.stringify(this.opConfig.alertRecipientsMap);
        this._changeDetectorRef.detectChanges();
    }

    private _parseRecipients(raw: string | null): Record<string, { roles: string[]; emails: string[] }> | null {
        if (!raw) return null;
        try {
            return JSON.parse(raw);
        } catch {
            return null;
        }
    }

    private _loadAuditLogs(): void {
        this.auditLogsLoading = true;
        this._changeDetectorRef.detectChanges();
        this._organizationService
            .getAuditLogs(this.orgForm.OrganizationInfoId)
            .pipe(
                takeUntil(this._unsubscribeAll),
                finalize(() => {
                    this.auditLogsLoading = false;
                    this._changeDetectorRef.detectChanges();
                }),
            )
            .subscribe({
                next: (logs) => {
                    this.auditLogs = logs;
                    this._changeDetectorRef.detectChanges();
                },
            });
    }
}
