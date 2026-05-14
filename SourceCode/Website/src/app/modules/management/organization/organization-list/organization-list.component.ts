import * as XLSX from "xlsx";
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { TranslocoService } from "@jsverse/transloco";
import { OrganizationContact, OrganizationInfo } from "app/core/domains/organization-management/organization.model";
import { eContactType } from "app/core/enums/organization-management/enum-contact-type.enum";
import { eOrganizationStatus } from "app/core/enums/organization-management/enum-organization-status.enum";
import { OrganizationService } from "app/core/services/organization-management/organization.service";
import { ButtonActionService } from "app/core/services/button-action/button-action.service";
import { SharedModule } from "app/shared/shared.module";
import { Subject, takeUntil } from "rxjs";
import { OrganizationSystemService } from "../services/organization-system.service";
import { eActionButton } from "app/core/enums/action-button.enum";
import { confirm } from "devextreme/ui/dialog";
import { NotificationService } from "app/core/services/notification/notification.service";
import { DatePipe } from "@angular/common";
import { eOrganizationType } from "app/core/enums/organization-management/enum-organization-type.enum";
import { eOrganizationPlanType } from "app/core/enums/organization-management/enum-organization-plan-type.enum";
import { OrganizationPopupComponent } from "../organization-popup/organization-popup.component";

@Component({
    selector: "organization-list",
    templateUrl: "./organization-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule, OrganizationPopupComponent],
    providers: [OrganizationSystemService, DatePipe],
})
export class OrganizationListComponent implements OnInit, OnDestroy {
    public loadingVisible: boolean = false;

    public organizations: OrganizationInfo[] = [];
    public filteredOrganizations: OrganizationInfo[] = [];

    public searchText: string = "";
    public selectedType: number | null = null;
    public selectedPlan: number | null = null;

    public typeFilterOptions: { value: number | null; text: string }[] = [];
    public planFilterOptions: { value: number | null; text: string }[] = [];

    public pageIndex: number = 0;
    public pageSize: number = 10;

    public actionButtonsMenu: any[] = [];
    public selectedStatFilter: number | "all" = "all";

    private _unsubscribeAll: Subject<any> = new Subject<any>();

    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _organizationService: OrganizationService,
        private _buttonActionService: ButtonActionService,
        private _notificationService: NotificationService,
        private _orgSystemService: OrganizationSystemService,
        private _datePipe: DatePipe,
    ) {}

    ngOnInit(): void {
        this.actionButtonsMenu = this._buttonActionService.createActionButtons([eActionButton.EDIT, eActionButton.DELETE]);

        this._buildFilterOptions();

        this._organizationService.organizations$.pipe(takeUntil(this._unsubscribeAll)).subscribe((orgs) => {
            this.organizations = orgs ?? [];
            this.applyFilters();
            this._changeDetectorRef.detectChanges();
        });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next(true);
        this._unsubscribeAll.complete();
    }

    private _buildFilterOptions(): void {
        const t = (k: string) => this._translocoService.translate(k);

        this.typeFilterOptions = [
            { value: null, text: t("organization-system.filter-all-types") },
            { value: eOrganizationType.Building, text: t("organization-system.type-building") },
            { value: eOrganizationType.Factory, text: t("organization-system.type-factory") },
            { value: eOrganizationType.Campus, text: t("organization-system.type-campus") },
            { value: eOrganizationType.Prison, text: t("organization-system.type-prison") },
            { value: eOrganizationType.Warehouse, text: t("organization-system.type-warehouse") },
            { value: eOrganizationType.Other, text: t("organization-system.type-other") },
        ];

        this.planFilterOptions = [
            { value: null, text: t("organization-system.filter-all-plans") },
            { value: eOrganizationPlanType.Standard, text: t("organization-system.plan-type-standard") },
            { value: eOrganizationPlanType.Professional, text: t("organization-system.plan-type-professional") },
            { value: eOrganizationPlanType.Enterprise, text: t("organization-system.plan-type-enterprise") },
        ];
    }

    applyFilters(): void {
        let result = [...this.organizations];

        if (this.selectedStatFilter !== "all") {
            result = result.filter((o) => o.OrganizationStatusId === this.selectedStatFilter);
        }

        if (this.searchText?.trim()) {
            const keyword = this.searchText.trim().toLowerCase();
            result = result.filter((o) => o.OrganizationName.toLowerCase().includes(keyword) || o.OrganizationCode.toLowerCase().includes(keyword));
        }

        if (this.selectedType !== null) {
            result = result.filter((o) => o.OrganizationTypeId === this.selectedType);
        }

        if (this.selectedPlan !== null) {
            result = result.filter((o) => o.getPlanTypeId() === this.selectedPlan);
        }

        this.filteredOrganizations = result;
        this._changeDetectorRef.detectChanges();
    }

    selectStatFilter(filter: number | "all"): void {
        this.selectedStatFilter = this.selectedStatFilter === filter ? "all" : filter;
        this.applyFilters();
    }

    getStatCardClass(filter: number | "all", color: "blue" | "green" | "yellow" | "red"): string {
        const isActive = this.selectedStatFilter === filter;
        const hasSelection = this.selectedStatFilter !== "all";
        const isDimmed = hasSelection && !isActive;

        const colorMap: Record<string, { border: string; bg: string; ring: string }> = {
            blue: { border: "border-blue-200", bg: "bg-blue-50", ring: "ring-2 ring-blue-400 shadow-md" },
            green: { border: "border-green-200", bg: "bg-green-50", ring: "ring-2 ring-green-400 shadow-md" },
            yellow: { border: "border-yellow-200", bg: "bg-yellow-50", ring: "ring-2 ring-yellow-400 shadow-md" },
            red: { border: "border-red-200", bg: "bg-red-50", ring: "ring-2 ring-red-400 shadow-md" },
        };

        const c = colorMap[color];
        const base = `${c.border} ${isActive || !hasSelection ? c.bg : "bg-white"}`;
        const active = isActive ? c.ring : "";
        const dimmed = isDimmed ? "opacity-50" : "";

        return `${base} ${active} ${dimmed}`.trim();
    }

    onSearchChanged(): void {
        this.applyFilters();
    }

    countByStatus(statusId: eOrganizationStatus): number {
        return this.organizations.filter((o) => o.OrganizationStatusId === statusId).length;
    }

    getRowNumber(rowIndex: number): number {
        return this.pageIndex * this.pageSize + rowIndex + 1;
    }

    handleOptionChanged(e: any): void {
        if (e.fullName === "paging.pageIndex") this.pageIndex = e.value;
        if (e.fullName === "paging.pageSize") this.pageSize = e.value;
    }

    onSelectionChanged(_event: any): void {
        this._changeDetectorRef.markForCheck();
    }

    getActionButtons(row: OrganizationInfo): any[] {
        const canDelete = row.OrganizationStatusId === eOrganizationStatus.Suspended || row.OrganizationStatusId === eOrganizationStatus.Deactivated;
        return this.actionButtonsMenu.filter((btn) => btn.id !== eActionButton.DELETE || canDelete);
    }

    onItemClick(event: { itemData: { id: eActionButton } }, data: OrganizationInfo): void {
        switch (event.itemData.id) {
            case eActionButton.EDIT:
                this.editOrganization(data);
                break;
            case eActionButton.DELETE:
                this.deleteOrganization(data);
                break;
        }
    }

    createOrganization(): void {
        this._orgSystemService.displayOrganization(new OrganizationInfo());
        this._orgSystemService.setPopupVisibility(true);
        this._changeDetectorRef.detectChanges();
    }

    editOrganization(org: OrganizationInfo): void {
        this._orgSystemService.displayOrganization(org);
        this._orgSystemService.setPopupVisibility(true);
        this._changeDetectorRef.detectChanges();
    }

    deleteOrganization(org: OrganizationInfo): void {
        const message = this._translocoService.translate("organization-system.dialog-delete-msg", { name: org.OrganizationName });
        confirm(message, this._translocoService.translate("organization-system.dialog-confirm")).then((confirmed) => {
            if (!confirmed) return;
            this.loadingVisible = true;
            this._changeDetectorRef.detectChanges();
            this._organizationService
                .archiveOrganization(org.OrganizationInfoId)
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe({
                    next: () => {
                        this._notificationService.showNotificationBySuccessCode("organization-system.notification-delete-successfully");
                        this.loadingVisible = false;
                        this._changeDetectorRef.detectChanges();
                    },
                    error: () => {
                        this.loadingVisible = false;
                        this._changeDetectorRef.detectChanges();
                    },
                });
        });
    }

    getPrimaryContact(org: OrganizationInfo): OrganizationContact | null {
        return org.OrganizationContacts?.find((c) => c.ContactTypeId === eContactType.Primary) ?? null;
    }

    exportData(): void {
        const t = (k: string) => this._translocoService.translate(k);
        const rows = this.filteredOrganizations.map((org, i) => {
            const contact = this.getPrimaryContact(org);
            const plan = org.getActivePlan();
            return {
                [t("organization-system.col-no")]: i + 1,
                [t("organization-system.col-name")]: org.OrganizationName,
                [t("organization-system.col-code")]: org.OrganizationCode,
                [t("organization-system.col-type")]: org.TypeName,
                [t("organization-system.col-plan")]: org.getPlanText(),
                [t("organization-system.col-primary-contact")]: contact ? `${contact.FullName} (${contact.Email})` : "",
                [t("organization-system.col-expiry")]: plan ? (this._datePipe.transform(plan.PlanExpiresAt, "d/M/yyyy") ?? "") : "",
                [t("organization-system.col-status")]: org.getStatusText(),
                [t("updated-col")]: this._datePipe.transform(org.UpdatedAt, "HH:mm:ss dd/MM/yyyy") ?? "",
            };
        });

        const ws = XLSX.utils.json_to_sheet(rows);
        const wb = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, t("organization-system.list-title"));
        XLSX.writeFile(wb, `organizations_${this._datePipe.transform(new Date(), "yyyyMMdd_HHmmss")}.xlsx`);
    }
}
