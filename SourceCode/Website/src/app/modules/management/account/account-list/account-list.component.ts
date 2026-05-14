import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { TranslocoService } from "@jsverse/transloco";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { ButtonActionService } from "app/core/services/button-action/button-action.service";
import { SharedModule } from "app/shared/shared.module";
import { combineLatest, finalize, Subject, takeUntil } from "rxjs";
import { AccountSystemService } from "../services/account-system.service";
import { eActionButton } from "app/core/enums/action-button.enum";
import { AccountPopupComponent } from "../account-popup/account-popup.component";
import { eNotificationType, NotificationHelper } from "app/core/utilities/notification.helper";
import { confirm } from "devextreme/ui/dialog";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { NotificationService } from "app/core/services/notification/notification.service";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { eRole } from "app/core/enums/account-management/enum-role.enum";
import { OrganizationService } from "app/core/services/organization-management/organization.service";

@Component({
    selector: "account-list",
    templateUrl: "./account-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule, AccountPopupComponent],
    providers: [AccountSystemService],
})
export class AccountListComponent implements OnInit, AfterViewInit, OnDestroy {
    //Khởi tạo
    public loadingVisible: boolean = false;
    public isloading: boolean = false;

    public accountLogin: AccountInfo = new AccountInfo();
    public isAdmin: boolean = false;

    public accounts: AccountInfo[] = [];
    public accountSelected: AccountInfo = new AccountInfo();
    public accountTemp: AccountInfo | undefined = undefined;
    public accountTempIndex: number = 0;

    public accountGroups: AccountGroupInfo[] = [];
    public isSuperAdmin: boolean = false;
    public organizationMap: Map<number, string> = new Map();
    //Data gird 
    public selectedItemKeys: any[] = [];
    public pageIndex: number = 0;
    public pageSize: number = 10;

    //Menu buttons
    public actionButtonsMenu: any[] = [];

    private _unsubscribeAll: Subject<any> = new Subject<any>();
    
    constructor(
        private _translocoService: TranslocoService,
        private _changeDetectorRef: ChangeDetectorRef,
        private _buttonActionService: ButtonActionService,
        private _accountService: AccountService,
        private _accountSystemService: AccountSystemService,
        private _accountGroupService: AccountGroupService,
        private _notificationService: NotificationService,
        private _appStorageService: AppStorageService,
        private _organizationService: OrganizationService,
    ) {
        this.editAccount = this.editAccount.bind(this);
        this.removeAccount = this.removeAccount.bind(this);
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
            eActionButton.EDIT,
            eActionButton.DELETE,
        ]);

        combineLatest([this._accountService.account$, this._accountService.accounts$, this._accountGroupService.accountGroups$])
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe(([account, accounts, accountGroups]) => {
            //Account Login
            this.accountLogin = account;

            if (this.accountLogin?.AccountRelationships?.[0]?.AccountGroupInfoId == 1) {
                this.isAdmin = true;
            }

            const visibleAccounts = (accounts ?? []).filter((x) => !x.Archive);

            if(this.isAdmin){
                //Admin
                this.accounts = visibleAccounts;
            } else{
                //Customer 
                this.accounts = visibleAccounts.filter(
                    (x) => x.AccountRelationships?.[0]?.AccountGroupInfoId == this.accountLogin?.AccountRelationships?.[0]?.AccountGroupInfoId
                );
            }

            this.accountGroups = accountGroups ?? [];
            this.accounts.forEach(ac => {
                ac.getExtras();
                ac.populateAccountGroups(this.accountGroups);
                ac.getAccountRelationship();
            })
            this.isloading = false;
            this._changeDetectorRef.detectChanges();
        });

        //Thao tác với list
        //Cập nhật lại vừa thêm, cập nhật trong danh sách hiển thị
        this._accountSystemService.getUpdateAccountEvent$.subscribe((account: AccountInfo) => {
            if (account) {
                account.getExtras();
                account.populateAccountGroups(this.accountGroups);
                var accountSelected = this.accounts.find((s) => s.AccountInfoId == account.AccountInfoId);
                if (accountSelected) {
                    accountSelected.copyData(account);
                    accountSelected.getExtras();
                    accountSelected.populateAccountGroups(this.accountGroups);
                    this._changeDetectorRef.detectChanges();
                } else {
                    this.accounts.push(account);
                }
            }
        });

        //Cập nhật lại phần tử trong mảng nếu hủy bỏ thao tác chỉnh sửa
        this._accountSystemService.getCancelUpdateAccountEvent$.subscribe((account: AccountInfo) => {
            if (account) {
                var accountSelected = this.accounts[this.accountTempIndex];
                if (accountSelected && this.accountTemp) {
                    accountSelected.copyData(this.accountTemp);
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
    getAccountNumber(rowIndex: number): number {
        return this.pageIndex * this.pageSize + rowIndex + 1;
        //đánh số thứ tự bảng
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
                this.editAccount(data);
                break;
            case eActionButton.DELETE:
                this.removeAccount(data);
                break;
        }
    }

    //Cấu hình nút button cho từng đối tượng
    getActionButtons(row: AccountInfo) {
        return this.actionButtonsMenu;
    }

    //Data grid function
    addNewAccount(): void {
        this.accountSelected = new AccountInfo();
        this.accountSelected.IsChangePassword = true;
        this._accountSystemService.displayAccount(this.accountSelected);
        this._accountSystemService.setAccountPopupVisibility(true);
        this._changeDetectorRef.detectChanges();
    }

    editAccount(e: any) {
        var accountSelected = this.accounts.find((s) => s.AccountInfoId == e.AccountInfoId);
        if (accountSelected) {
            this.accountTemp = accountSelected.shallowCopy();
            this.accountTempIndex = this.accounts.indexOf(accountSelected);
            this.accountSelected = accountSelected;
            this._accountSystemService.displayAccount(this.accountSelected);
            this._accountSystemService.setAccountPopupVisibility(true);
            this._changeDetectorRef.detectChanges();
        }
    }

    removeAccount(e: any) {
        const accountSelected = this.accounts.find((s) => s.AccountInfoId == e.AccountInfoId);
        if (accountSelected) {
            const accountId = accountSelected.AccountInfoId;
            var message = this._translocoService.translate("account-system.list-account-dialog-remove", { name: accountSelected.Username });
            let result = confirm(message, this._translocoService.translate("account-system.dialog-confirm"));
            result.then((dialogResult: any) => {
                if (dialogResult) {
                    this.loadingVisible = true;
                    this._changeDetectorRef.detectChanges();
                    this._accountService
                        .removeAccount(accountId)
                        .pipe(
                            takeUntil(this._unsubscribeAll),
                            finalize(() => {
                                this.loadingVisible = false;
                                this._changeDetectorRef.detectChanges();
                            })
                        )
                        .subscribe({
                            next: (isRemoved) => {
                                if (isRemoved) {
                                    this.accounts = this.accounts.filter((x) => x.AccountInfoId !== accountId);
                                    this._accountSystemService.removeAccount(accountSelected);
                                    this._accountService.getAccounts().pipe(takeUntil(this._unsubscribeAll)).subscribe();
                                    this._notificationService.showNotificationBySuccessCode("account-system.notification-delete-successfully");
                                    this._changeDetectorRef.detectChanges();
                                }
                            },
                        });
                }
            });
        }
    }
    

}
