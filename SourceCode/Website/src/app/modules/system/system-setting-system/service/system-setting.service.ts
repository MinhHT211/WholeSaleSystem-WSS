import { SystemSetting } from "app/core/domains/system-management/system-setting/system-setting.model";
import { BehaviorSubject, Observable } from "rxjs";

export class SystemSettingSystemService {
    /**
     * Set visibility
     */
    private _settingPopupVisibilityEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get settingPopupVisibilityEvent$(): Observable<any> {
        return this._settingPopupVisibilityEvent.asObservable();
    }
    public setSettingPopupVisibility(visibilityFlag: boolean) {
        this._settingPopupVisibilityEvent.next(visibilityFlag);
    }

    /**
     * Display
     */
    private _displaySettingEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getDisplaySettingEvent$(): Observable<any> {
        return this._displaySettingEvent.asObservable();
    }
    public displaySetting(setting: SystemSetting) {
        this._displaySettingEvent.next(setting);
    }

    /**
     * Update
     */
    private _updateSettingEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getUpdateSettingEvent$(): Observable<any> {
        return this._updateSettingEvent.asObservable();
    }
    public updateSetting(setting: SystemSetting) {
        this._updateSettingEvent.next(setting);
    }

    /**
     * Remove
     */
    private _removeSettingEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getRemoveSettingEvent$(): Observable<any> {
        return this._removeSettingEvent.asObservable();
    }
    public removeSetting(setting: SystemSetting) {
        this._removeSettingEvent.next(setting);
    }

    /**
     * Cancel update
     */
    private _cancelUpdateSettingEvent: BehaviorSubject<any> = new BehaviorSubject(null);
    get getCancelUpdateSettingEvent$(): Observable<any> {
        return this._cancelUpdateSettingEvent.asObservable();
    }
    public cancelUpdateSetting(setting: SystemSetting) {
        this._cancelUpdateSettingEvent.next(setting);
    }
}
