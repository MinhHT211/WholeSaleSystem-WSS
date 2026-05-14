import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { TranslocoService } from '@jsverse/transloco';
import { SafeHtmlPipe } from "app/shared/pipes/safehtml.pipe";
import { SharedModule } from "app/shared/shared.module";
import DxDataGrid from "devextreme/ui/data_grid";
import ArrayStore from "devextreme/data/array_store";
import DataSource from "devextreme/data/data_source";
import { Subject } from "rxjs";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { AccountService } from "app/core/services/account-management/individual/account.service";

@Component({
    selector: "account-dropdown-list",
    templateUrl: "./account-dropdown-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule, SafeHtmlPipe],
})
export class AccountDropdownListComponent implements OnInit, AfterViewInit, OnDestroy {
    @Input() accounts: AccountInfo[];
    @Input() gridBoxAccountValue: number[];
    @Output() onAccountValueChanged = new EventEmitter<number>();

    public loadingVisible: boolean = false;
    public buttonLoadAccountText: string = "";

    public accountsDataSource: DataSource;
    public isAccountGridBoxOpened: boolean = false;
    public pageAccountGridIndex: number = 0;
    public pageAccountGridSize: number = 50;

    private _dataGrid: DxDataGrid;
    private _unsubscribeAll: Subject<any>;
    // -----------------------------------------------------------------------------------------------------
    // @ Constructor
    // -----------------------------------------------------------------------------------------------------
    /**
     * Constructor
     *
     */
    constructor(private _changeDetectorRef: ChangeDetectorRef,
        private _translocoService: TranslocoService,
        private _accountService: AccountService) {
        // Set the private defaults
        this._unsubscribeAll = new Subject();
    }
    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------
    /**
     * On init
     */
    ngOnInit() {}

    /**
     *
     */
    ngAfterViewInit(): void {
        this._accountService.accounts$.subscribe((accounts) => {
            if (accounts) {
                this.accounts = accounts;

                this.accountsDataSource = new DataSource({
                    store: new ArrayStore({
                        key: "AccountInfoId",
                        data: this.accounts,
                    }),
                });
                this.loadingVisible = false;
                this._changeDetectorRef.detectChanges();
            }
        });
        this._changeDetectorRef.detectChanges();
    }

    /**
     * On destroy
     */
    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(true);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Account Grid methods
    // -----------------------------------------------------------------------------------------------------
    public getRowIndexOffset(dataGrid) {
        const currentRowIndex = dataGrid.getRowIndexByKey(dataGrid.getSelectedRowKeys()[0]) + 1;
        const offset = dataGrid.getController("data").getRowIndexOffset();
        const realIndex = currentRowIndex + offset;

        return offset;
    }

    public getAccountNumber(rowIndex: number) {
        var offset = this.getRowIndexOffset(this._dataGrid);
        rowIndex = rowIndex + offset;
        return this.pageAccountGridIndex * this.pageAccountGridSize + rowIndex + 1;
    }

    handleAccountGridInitialized(e) {
        this._dataGrid = e.component;
    }

    handleAccountGridOptionChanged(e: any): void {
        if (e.fullName == "paging.pageIndex") {
            this.pageAccountGridIndex = e.value;
        }
        if (e.fullName == "paging.pageSize") {
            this.pageAccountGridSize = e.value;
        }
    }

    handleAccountDropDownOptionChanged(e) {
        if (e.name === "value") {
            this.isAccountGridBoxOpened = false;
            this._changeDetectorRef.detectChanges();
        }
    }

    onAccountChanged(e: any): void {
        if (e.value == undefined || e.value.length == 0 || e.value[0] == undefined) {
            return;
        }

        this.onAccountValueChanged.emit(e.value[0]);
    }
}
