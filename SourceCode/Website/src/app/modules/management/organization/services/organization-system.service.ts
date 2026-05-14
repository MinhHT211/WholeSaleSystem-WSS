import { Injectable } from "@angular/core";
import { OrganizationInfo } from "app/core/domains/organization-management/organization.model";
import { BehaviorSubject, Observable } from "rxjs";

@Injectable({
    providedIn: 'root',
})
export class OrganizationSystemService {
    private _popupVisibilityEvent: BehaviorSubject<boolean> = new BehaviorSubject(false);
    get popupVisibilityEvent$(): Observable<boolean> {
        return this._popupVisibilityEvent.asObservable();
    }
    public setPopupVisibility(flag: boolean): void {
        this._popupVisibilityEvent.next(flag);
    }

    private _displayOrgEvent: BehaviorSubject<OrganizationInfo | null> = new BehaviorSubject<OrganizationInfo | null>(null);
    get getDisplayOrgEvent$(): Observable<OrganizationInfo | null> {
        return this._displayOrgEvent.asObservable();
    }
    public displayOrganization(org: OrganizationInfo): void {
        this._displayOrgEvent.next(org);
    }

}
