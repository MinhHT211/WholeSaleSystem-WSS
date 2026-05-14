import { Injectable } from "@angular/core";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { BehaviorSubject, Observable } from "rxjs";

@Injectable()
export class AccountGroupSystemService {
    // Account Group Popup
    /**
     * Set visibility
     */
    private _accountGroupPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get accountGroupPopupVisibilityEvent$(): Observable<any> {
        return this._accountGroupPopupVisibilityEvent.asObservable();
    }
    public setAccountGroupPopupVisibility(visibilityFlag: boolean) {
        this._accountGroupPopupVisibilityEvent.next(visibilityFlag);
    }

    /**
     * Display
     */
    private _displayAccountGroupEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getDisplayAccountGroupEvent$(): Observable<any> {
        return this._displayAccountGroupEvent.asObservable();
    }
    public displayAccountGroup(accountGroup: AccountGroupInfo) {
        this._displayAccountGroupEvent.next(accountGroup);
    }

    /**
     * Update
     */
    private _updateAccountGroupEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getUpdateAccountGroupEvent$(): Observable<any> {
        return this._updateAccountGroupEvent.asObservable();
    }
    public updateAccountGroup(accountGroup: AccountGroupInfo) {
        this._updateAccountGroupEvent.next(accountGroup);
    }

    /**
     * Remove
     */
    private _removeAccountGroupEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getRemoveAccountGroupEvent$(): Observable<any> {
        return this._removeAccountGroupEvent.asObservable();
    }
    public removeAccountGroup(accountGroup: AccountGroupInfo) {
        this._removeAccountGroupEvent.next(accountGroup);
    }

    /**
     * Cancel update
     */
    private _cancelUpdateAccountGroupEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getCancelUpdateAccountGroupEvent$(): Observable<any> {
        return this._cancelUpdateAccountGroupEvent.asObservable();
    }
    public cancelUpdateAccountGroup(accountGroup: AccountGroupInfo) {
        this._cancelUpdateAccountGroupEvent.next(accountGroup);
    }

    private _currentAccountGroupId: BehaviorSubject<number> = new BehaviorSubject(0);
    get currentAccountGroupId$(): Observable<number> {
        return this._currentAccountGroupId.asObservable();
    }
    public setCurrentAccountGroupId(accountGroupId: number) {
        this._currentAccountGroupId.next(accountGroupId);
    }

    /**
     * Current tab status for popup
     */
    private _currentTabStatus: BehaviorSubject<number> = new BehaviorSubject(1);
    get currentTabStatus$(): Observable<number> {
        return this._currentTabStatus.asObservable();
    }
    public setCurrentTabStatus(tabStatus: number) {
        this._currentTabStatus.next(tabStatus);
    }
}
