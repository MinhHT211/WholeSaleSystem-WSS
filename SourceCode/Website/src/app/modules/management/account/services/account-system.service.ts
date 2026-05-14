import { Injectable } from "@angular/core";
import { AccountGroupInfo } from "app/core/domains/account-management/individual/account-group.model";
import { AccountInfo } from "app/core/domains/account-management/individual/account.model";
import { BehaviorSubject, Observable } from "rxjs";

@Injectable()   
export class AccountSystemService {
    /**
     * Set visibility
     */
    private _accountPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get accountPopupVisibilityEvent$(): Observable<any> {
        return this._accountPopupVisibilityEvent.asObservable();
    }
    public setAccountPopupVisibility(visibilityFlag: boolean) {
        this._accountPopupVisibilityEvent.next(visibilityFlag);
    }

    /**
     * Display 
     */
    private _displayAccountEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getDisplayAccountEvent$(): Observable<any> {
        return this._displayAccountEvent.asObservable();
    }
    public displayAccount(account: AccountInfo) {
        this._displayAccountEvent.next(account);
    }

    /**
     * Update 
     */
    private _updateAccountEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getUpdateAccountEvent$(): Observable<any> {
        return this._updateAccountEvent.asObservable();
    }
    public updateAccount(account: AccountInfo) {
        this._updateAccountEvent.next(account);
    }

    /**
     * Remove 
     */
    private _removeAccountEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getRemoveAccountEvent$(): Observable<any> {
        return this._removeAccountEvent.asObservable();
    }
    public removeAccount(account: AccountInfo) {
        this._removeAccountEvent.next(account);
    }

    /**
    * Cancel update 
    */
        private _cancelUpdateAccountEvent: BehaviorSubject<any> = new BehaviorSubject(null);
        get getCancelUpdateAccountEvent$(): Observable<any> {
            return this._cancelUpdateAccountEvent.asObservable();
        }
        public cancelUpdateAccount(account: AccountInfo) {
            this._cancelUpdateAccountEvent.next(account);
        }
}
