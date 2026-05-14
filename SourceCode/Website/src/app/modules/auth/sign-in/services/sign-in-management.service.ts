import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable } from "rxjs";

@Injectable({
    providedIn: "root",
})
export class SignInManagementService {
    /**
     * Set visibility
     */
    private _signupPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get signupPopupVisibilityEvent$(): Observable<any> {
        return this._signupPopupVisibilityEvent.asObservable();
    }
    public setsignupPopupVisibility(visibilityFlag: boolean) {
        this._signupPopupVisibilityEvent.next(visibilityFlag);
    }

    private _signupComplexPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get signupComplexPopupVisibilityEvent$(): Observable<any> {
        return this._signupComplexPopupVisibilityEvent.asObservable();
    }

    public setsignupComplexPopupVisibility(visibilityFlag: boolean) {
        this._signupComplexPopupVisibilityEvent.next(visibilityFlag);
    }

    private _signupPersonalTrainerPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get signupPersonalTrainerPopupVisibilityEvent$(): Observable<any> {
        return this._signupPersonalTrainerPopupVisibilityEvent.asObservable();
    }
    public setsignupPersonalTrainerPopupVisibility(visibilityFlag: boolean) {
        this._signupPersonalTrainerPopupVisibilityEvent.next(visibilityFlag);
    }
    /**
     *
     */
    public cleanSubjects() {
        this._signupPopupVisibilityEvent.next(null);
        this._signupPopupVisibilityEvent.complete();

        this._signupComplexPopupVisibilityEvent.next(null);
        this._signupComplexPopupVisibilityEvent.complete();

        this._signupPersonalTrainerPopupVisibilityEvent.next(null);
        this._signupPersonalTrainerPopupVisibilityEvent.complete();
    }
}
