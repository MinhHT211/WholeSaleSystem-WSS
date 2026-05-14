import { BaseModel } from "../base.model";
import { eOrganizationStatus } from "app/core/enums/organization-management/enum-organization-status.enum";
import { eOrganizationPlanType } from "app/core/enums/organization-management/enum-organization-plan-type.enum";
import { eOrganizationType } from "app/core/enums/organization-management/enum-organization-type.enum";

export class PlanConfig {
    public PlanConfigId: number = 0;
    public PlanTypeId: number = 0;
    public MaxRobots: number = 0;
    public MaxSites: number = 0;
    public MaxUsers: number = 0;
    public MaxZones: number = 0;
    public EventRetentionDays: number = 0;
    public AlertRetentionDays: number = 0;
    public LogRetentionDays: number = 0;
    public VideoRetentionDays: number = 0;
    public DurationDays: number = 0;
}

export class OrganizationPlanLog {
    public PlanLogId: number = 0;
    public OrganizationInfoId: number = 0;
    public ActionTypeId: number = 0;
    public OrganizationPlanTypeId: number = 0;
    public OldLimitJson: string | null = null;
    public NewLimitJson: string = "";
    public EffectiveDate: Date = new Date();
    public ExpiryDate: Date = new Date();
    public CreatedAt: Date = new Date();
}

export class OrganizationAuditLog {
    public OrganizationAuditLogId: number = 0;
    public OrganizationInfoId: number = 0;
    public ActionId: number = 0;
    public ActorId: number = 0;
    public BeforeJson: string | null = null;
    public AfterJson: string | null = null;
    public Description: string | null = null;
    public CreatedAt: Date = new Date();
}

export class OrganizationConfig {
    public OrganizationConfigId: number = 0;
    public OrganizationInfoId: number = 0;
    public OperationStartTime: string | null = null;
    public OperationEndTime: string | null = null;
    public OperatingDays: string | null = null;
    public DefaultSeverityMap: string | null = null;
    public DefaultAlertRecipients: string | null = null;
}

export class OrganizationExtraInfo {
    public OrganizationExtraInfoId: number = 0;
    public OrganizationInfoId: number = 0;
    public InfoExtraKey: string = "";
    public InfoExtraValue: string = "";
}

export class OrganizationContact {
    public OrganizationContactId: number = 0;
    public OrganizationInfoId: number = 0;
    public ContactTypeId: number = 1;
    public FullName: string = "";
    public Email: string = "";
    public Phone: string = "";
    public Position: string = "";
    public IsActive: boolean = true;
}

export class OrganizationFeatureFlag {
    public OrganizationFeatureId: number = 0;
    public OrganizationInfoId: number = 0;
    public FeatureKeyId: number = 0;
    public IsEnabled: boolean = false;
}

export class OrganizationPlan extends BaseModel {
    public OrganizationPlanId: number = 0;
    public OrganizationInfoId: number = 0;
    public OrganizationPlanTypeId: eOrganizationPlanType = eOrganizationPlanType.Standard;
    public ActionTypeId: number = 0;
    public MaxRobots: number = 0;
    public MaxSites: number = 0;
    public MaxUsers: number = 0;
    public MaxZones: number = 0;
    public EventRetentionDays: number = 0;
    public AlertRetentionDays: number = 0;
    public LogRetentionDays: number = 0;
    public VideoRetentionDays: number = 0;
    public PlanStartedAt: Date = new Date();
    public PlanExpiresAt: Date = new Date();
}

export class OrganizationInfo extends BaseModel {
    public OrganizationInfoId: number = 0;
    public OrganizationCode: string = "";
    public OrganizationName: string = "";
    public OrganizationTypeId: eOrganizationType = eOrganizationType.Building;
    public OrganizationStatusId: eOrganizationStatus = eOrganizationStatus.Active;
    public SuspendedAt: Date | null = null;
    public SuspendedReason: string | null = null;
    public DeactivatedAt: Date | null = null;
    public DeactivatedReason: string | null = null;

    public OrganizationExtraInfos: OrganizationExtraInfo[] = [];
    public OrganizationPlans: OrganizationPlan[] = [];
    public OrganizationContacts: OrganizationContact[] = [];
    public OrganizationFeatures: OrganizationFeatureFlag[] = [];
    public OrganizationConfigs: OrganizationConfig | null = null;

    // Computed display fields (populated from extras)
    public DisplayName: string = "";
    public LogoUrl: string = "";
    public Address: string = "";

    // Computed display fields
    public TypeName: string = "";
    public StatusName: string = "";
    public PlanName: string = "";

    // ---- Extras helpers ----
    private _getExtraValue(key: string): string {
        return this.OrganizationExtraInfos.find((e) => e.InfoExtraKey === key)?.InfoExtraValue ?? "";
    }

    private _setExtraValue(key: string, value: string): void {
        const existing = this.OrganizationExtraInfos.find((e) => e.InfoExtraKey === key);
        if (existing) {
            existing.InfoExtraValue = value;
        } else {
            const extra = new OrganizationExtraInfo();
            extra.InfoExtraKey = key;
            extra.InfoExtraValue = value;
            extra.OrganizationInfoId = this.OrganizationInfoId;
            this.OrganizationExtraInfos.push(extra);
        }
    }

    public getExtras(): void {
        this.DisplayName = this._getExtraValue("DisplayName");
        this.LogoUrl = this._getExtraValue("Logo");
        this.Address = this._getExtraValue("Address");
    }

    public setExtras(): void {
        this._setExtraValue("DisplayName", this.DisplayName);
        this._setExtraValue("Logo", this.LogoUrl);
        this._setExtraValue("Address", this.Address);
    }

    // ---- Plan helpers ----
    public getActivePlan(): OrganizationPlan | null {
        if (!this.OrganizationPlans || this.OrganizationPlans.length === 0) return null;
        return this.OrganizationPlans[this.OrganizationPlans.length - 1];
    }

    // ---- Display helpers ----
    public getTypeName(): string {
        switch (this.OrganizationTypeId) {
            case eOrganizationType.Building:
                return "Tòa nhà";
            case eOrganizationType.Factory:
                return "Nhà máy";
            case eOrganizationType.Campus:
                return "Khuôn viên";
            case eOrganizationType.Prison:
                return "Trại giam";
            case eOrganizationType.Warehouse:
                return "Kho";
            default:
                return "Khác";
        }
    }

    public getStatusText(): string {
        switch (this.OrganizationStatusId) {
            case eOrganizationStatus.Active:
                return "Hoạt động";
            case eOrganizationStatus.Suspended:
                return "Tạm ngưng";
            case eOrganizationStatus.Deactivated:
                return "Vô hiệu hóa";
            default:
                return "";
        }
    }

    public getStatusStyle(): string {
        switch (this.OrganizationStatusId) {
            case eOrganizationStatus.Active:
                return "border border-green-600 text-green-700 bg-green-50";
            case eOrganizationStatus.Suspended:
                return "border border-yellow-500 text-yellow-700 bg-yellow-50";
            case eOrganizationStatus.Deactivated:
                return "border border-red-500 text-red-700 bg-red-50";
            default:
                return "";
        }
    }

    public getPlanText(): string {
        const plan = this.getActivePlan();
        if (!plan) return "-";
        switch (plan.OrganizationPlanTypeId) {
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

    public getPlanStyle(): string {
        const plan = this.getActivePlan();
        if (!plan) return "";
        switch (plan.OrganizationPlanTypeId) {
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

    public getPlanTypeId(): eOrganizationPlanType | null {
        return this.getActivePlan()?.OrganizationPlanTypeId ?? null;
    }

    public populate(): void {
        this.TypeName = this.getTypeName();
        this.StatusName = this.getStatusText();
        this.PlanName = this.getPlanText();
        this.getExtras();
    }

    shallowCopy(): OrganizationInfo {
        const copy = new OrganizationInfo();
        copy.Active = this.Active;
        copy.Archive = this.Archive;
        copy.Description = this.Description;
        copy.CreatedAt = this.CreatedAt;
        copy.UpdatedAt = this.UpdatedAt;
        copy.OrganizationInfoId = this.OrganizationInfoId;
        copy.OrganizationCode = this.OrganizationCode;
        copy.OrganizationName = this.OrganizationName;
        copy.OrganizationTypeId = this.OrganizationTypeId;
        copy.OrganizationStatusId = this.OrganizationStatusId;
        copy.SuspendedReason = this.SuspendedReason;
        copy.DeactivatedReason = this.DeactivatedReason;
        copy.DisplayName = this.DisplayName;
        copy.LogoUrl = this.LogoUrl;
        copy.Address = this.Address;
        this.OrganizationExtraInfos.forEach((e) => copy.OrganizationExtraInfos.push({ ...e }));
        this.OrganizationPlans.forEach((p) => copy.OrganizationPlans.push({ ...p } as OrganizationPlan));
        return copy;
    }

    copyData(obj: OrganizationInfo): void {
        if (!obj) return;
        this.Active = obj.Active;
        this.Archive = obj.Archive;
        this.Description = obj.Description;
        this.CreatedAt = obj.CreatedAt;
        this.UpdatedAt = obj.UpdatedAt;
        this.OrganizationInfoId = obj.OrganizationInfoId;
        this.OrganizationCode = obj.OrganizationCode;
        this.OrganizationName = obj.OrganizationName;
        this.OrganizationTypeId = obj.OrganizationTypeId;
        this.OrganizationStatusId = obj.OrganizationStatusId;
        this.SuspendedReason = obj.SuspendedReason;
        this.DeactivatedReason = obj.DeactivatedReason;
        this.OrganizationExtraInfos.splice(0);
        obj.OrganizationExtraInfos.forEach((e) => this.OrganizationExtraInfos.push({ ...e }));
        this.OrganizationPlans.splice(0);
        obj.OrganizationPlans.forEach((p) => this.OrganizationPlans.push({ ...p } as OrganizationPlan));
        this.populate();
    }
}
