import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";
import { SharedModule } from "app/shared/shared.module";
import { finalize, Subject, takeUntil } from "rxjs";
import { AccountGroupSystemService } from "../services/account-group-system.service";
import { AccountGroupPopupComponent } from "../account-group-popup/account-group-popup.component";
import { ButtonActionService } from "app/core/services/button-action/button-action.service";
import { eActionButton } from "app/core/enums/action-button.enum";
import { TranslocoService } from "@jsverse/transloco";
import { confirm } from "devextreme/ui/dialog";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { NotificationService } from "app/core/services/notification/notification.service";

import { AccountService } from "app/core/services/account-management/individual/account.service";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { DxDataGridComponent } from "devextreme-angular";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { eRole } from "app/core/enums/account-management/enum-role.enum";
import { OrganizationService } from "app/core/services/organization-management/organization.service";


@Component({
    selector: "account-group-list",
    templateUrl: "./account-group-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule, AccountGroupPopupComponent],
    providers: [AccountGroupSystemService],
})
export class AccountGroupListComponent implements OnInit, AfterViewInit, OnDestroy {
    @ViewChild("groupsGrid", { static: false }) groupsGrid!: DxDataGridComponent;
    //Khởi tạo
    public loadingVisible: boolean = false;
    public isloading: boolean = false;

    public accountGroups: AccountGroupInfo[] = [];
    public accountGroupSelected: AccountGroupInfo = new AccountGroupInfo();
    public accountGroupTemp: AccountGroupInfo | undefined = undefined;
    public accountGroupTempIndex: number = 0;

    public isSuperAdmin: boolean = false;
    public organizationMap: Map<number, string> = new Map();

    //Data gird
    public selectedItemKeys: any[] = [];
    public pageIndex: number = 0;
    public pageSize: number = 10;

    //Menu buttons
    public actionButtonsMenu: any[] = [];

    //Popup
    public currentStatus: number = 1; //Status Panel
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonActionService: ButtonActionService,
        private _accountGroupService: AccountGroupService,
        private _accountGroupSystemService: AccountGroupSystemService,
        private _notificationService: NotificationService,
        private _appStorageService: AppStorageService,
        private _organizationService: OrganizationService,
    ) {
        this.editAccountGroup = this.editAccountGroup.bind(this);
        this.removeAccountGroup = this.removeAccountGroup.bind(this);
    }

    ngOnInit(): void {
        this.isSuperAdmin = this._appStorageService.roleId === eRole.Admin && this._appStorageService.organizationInfoId === 0;

        if (this.isSuperAdmin) {
            this._organizationService.organizations$
                .pipe(takeUntil(this._unsubscribeAll))
                .subscribe((orgs) => {
                    this.organizationMap = new Map(orgs.map((o) => [o.OrganizationInfoId, o.OrganizationName]));
                    this._changeDetectorRef.detectChanges();
                });
        }

        this.isloading = true;
        this._changeDetectorRef.detectChanges();

        this.actionButtonsMenu = this._buttonActionService.createActionButtons([
            eActionButton.DELETE,
        ]);

        this._accountGroupService.accountGroups$.subscribe((accountGroups) => {
            this.accountGroups = accountGroups;
            this.accountGroups.forEach((ag) => {
                ag.getExtras();
            });
            this.isloading = false;
            this._changeDetectorRef.detectChanges();
        });

        //Thao tác với list
        //Cập nhật lại vừa thêm, cập nhật trong danh sách hiển thị
        this._accountGroupSystemService.getUpdateAccountGroupEvent$.subscribe((accountGroup: AccountGroupInfo) => {
            if (accountGroup) {
                accountGroup.getExtras();
                var accountGroupSelected = this.accountGroups.find((s) => s.AccountGroupInfoId == accountGroup.AccountGroupInfoId);
                if (accountGroupSelected) {
                    accountGroupSelected.copyData(accountGroup);
                    accountGroupSelected.getExtras();
                    this._changeDetectorRef.detectChanges();
                } else {
                    this.accountGroups.push(accountGroup);
                }
            }
        });

        //Cập nhật lại phần tử trong mảng nếu hủy bỏ thao tác chỉnh sửa
        this._accountGroupSystemService.getCancelUpdateAccountGroupEvent$.subscribe((accountGroup: AccountGroupInfo) => {
            if (accountGroup) {
                var accountGroupSelected = this.accountGroups[this.accountGroupTempIndex];
                if (accountGroupSelected && this.accountGroupTemp) {
                    accountGroupSelected.copyData(this.accountGroupTemp);
                    this._changeDetectorRef.detectChanges();
                }
            }
        });
    }

    ngAfterViewInit(): void {}

    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(true);
        this._unsubscribeAll.complete();
    }

    // Data grid config
    getAccountGroupNumber(rowIndex: number): number {
        const pageIndex = this.groupsGrid?.instance?.pageIndex() ?? 0;
        const pageSize = this.groupsGrid?.instance?.pageSize() ?? 10;
        return pageIndex * pageSize + rowIndex + 1;
    }

    /**
     * Hiển thị tối đa 500 ký tự. >500 => "..."
     * Mỗi dòng tối đa 255 ký tự, >255 => "..."
     * Giữ xuống dòng và chèn <wbr/> mỗi chunk ký tự để wrap.
     */
    private escapeHtml(s: string): string {
    return s
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;");
    }
    
    wrapAndTruncateMultiline(
        s: string,
        chunk = 100,
        perLineMax = 255,
        totalMax = 500
    ): string {
        if (!s) return "";

        const safe = this.escapeHtml(s);
        const totalLen = safe.length;

        const lines = safe.split(/\r?\n/);
        const out: string[] = [];
        let used = 0;

        for (let i = 0; i < lines.length; i++) {
            if (used >= totalMax) break;

            let line = lines[i];
            let lineWasTruncated = false;

            // Giới hạn mỗi dòng 255 ký tự
            if (line.length > perLineMax) {
            line = line.slice(0, perLineMax);
            lineWasTruncated = true; // dòng này vượt 255 ký tự
            }

            const remaining = totalMax - used;
            const take = Math.min(remaining, line.length);
            let visible = line.slice(0, take);

            // chèn <wbr/> theo chunk
            const parts = visible.match(new RegExp(`.{1,${chunk}}`, "g")) || [visible];
            let withWbr = parts.join("<wbr/>");

            // nếu dòng bị cắt (vượt 255 ký tự) thì thêm "..." ở cuối dòng
            if (lineWasTruncated) {
            withWbr += "...";
            }

            out.push(withWbr);
            used += visible.length;

            if (i < lines.length - 1 && used < totalMax) {
            out.push("<br/>");
            }
        }

        const html = out.join("");

        // nếu toàn bộ nội dung > 500 ký tự thì thêm "..." ở cuối toàn văn
        return totalLen > totalMax ? html + "..." : html;
    }

    handleOptionChanged(e: any): void {
        if (e.fullName == "paging.pageIndex") {
            this.pageIndex = e.value;
        }
        if (e.fullName == "paging.pageSize") {
            this.pageSize = e.value;
        }
    }

    onSelectionChanged(data: any) {
        if (data.selectedRowKeys.length > 0) {
            this.selectedItemKeys = data.selectedRowKeys;
        } else {
            this.selectedItemKeys = data.selectedRowKeys;
        }

        this._changeDetectorRef.markForCheck();
    }

    onCellPrepared(e: any) {
        if (e && e.rowType === "data" && e.column.command === "edit") {
            // var group: AccountGroupInfo = e.data;
            // if (group.IsAdminGroup) {
            //     e.cellElement.classList.remove("dx-datagrid-edit");
            //     e.cellElement.innerHTML = "";
            // }
        }
    }

    //Menu Buttons
    onItemClick(event: { itemData: { id: number; text: string } }, data: any) {
        switch (event.itemData.id) {
            case eActionButton.EDIT:
                this.editAccountGroup(data);
                break;
            case eActionButton.DELETE:
                this.removeAccountGroup(data);
                break;
        }
    }

    //Cấu hình nút button cho từng đối tượng
    getActionButtons(row: AccountGroupInfo) {
        return this.actionButtonsMenu;
    }

    //Data grid function
    addNewAccountGroup(): void {
        this.accountGroupSelected = new AccountGroupInfo();
        this.currentStatus = 1;
        this._accountGroupSystemService.displayAccountGroup(this.accountGroupSelected);
        this._accountGroupSystemService.setAccountGroupPopupVisibility(true);
        this._changeDetectorRef.detectChanges();
    }

    editAccountGroup(e: any) {
        var accountGroupSelected = this.accountGroups.find((s) => s.AccountGroupInfoId == e.AccountGroupInfoId);
        if (accountGroupSelected) {
            this.accountGroupTemp = accountGroupSelected.shallowCopy();
            this.accountGroupTempIndex = this.accountGroups.indexOf(accountGroupSelected);
            this.accountGroupSelected = accountGroupSelected;
            this.currentStatus = 1;
            this._accountGroupSystemService.displayAccountGroup(this.accountGroupSelected);
            this._accountGroupSystemService.setAccountGroupPopupVisibility(true);
            this._changeDetectorRef.detectChanges();
        }
    }

    removeAccountGroup(e: any) {
        const accountGroupSelected = this.accountGroups.find((s) => s.AccountGroupInfoId == e.AccountGroupInfoId);
        if (accountGroupSelected) {
            //Validation
            if(accountGroupSelected.Balance != 0){
                const message = this._translocoService.translate("account-group-system.list-account-group-validation-remove");
                NotificationHelper.showNotification(message, eNotificationType.ERROR);
                return;
            }
            const accountGroupId = accountGroupSelected.AccountGroupInfoId;
            var message = this._translocoService.translate("account-group-system.list-account-group-dialog-remove", { name: accountGroupSelected.Name });
            let result = confirm(message, this._translocoService.translate("account-group-system.dialog-confirm"));
            result.then((dialogResult: any) => {
                if (dialogResult) {
                    this.loadingVisible = true;
                    this._changeDetectorRef.detectChanges();
                    this._accountGroupService
                        .removeAccountGroup(accountGroupId)
                        .pipe(
                            takeUntil(this._unsubscribeAll),
                            finalize(() => {
                                this.loadingVisible = false;
                                this._changeDetectorRef.detectChanges();
                            }),
                        )
                        .subscribe({
                            next: (isRemoved) => {
                                if (isRemoved) {
                                    this.accountGroups = this.accountGroups.filter(
                                        (group) => group.AccountGroupInfoId !== accountGroupId,
                                    );
                                    this._accountGroupSystemService.removeAccountGroup(accountGroupSelected);
                                    this._accountGroupService.getAccountGroups().pipe(takeUntil(this._unsubscribeAll)).subscribe();
                                    this._notificationService.showNotificationBySuccessCode("account-group-system.notification-delete-successfully");
                                    this._changeDetectorRef.detectChanges();
                                }
                            },
                        });
                }
            });
        }
    }


}
