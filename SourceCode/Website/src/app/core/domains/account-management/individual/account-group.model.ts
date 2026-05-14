import { eAccountGroupInformationKey } from "app/core/enums/account-management/enum-account-group-information-key.enum";
import { BaseModel } from "../../base.model";
import { AccountGroupInfoExtra } from "./account-group-extra.model";
import { AccountRelationship } from "./account-relationship.model";
import { InfoExtraUtility } from "app/core/utilities/infoextra.utility";
import { eRole } from "app/core/enums/account-management/enum-role.enum";
import { appStorageKeys, AppStorageService } from "app/core/app-storage/app.storage";

export class AccountGroupInfo extends BaseModel {
    public AccountGroupInfoId: number = 0;
    public Code: string = "";
    public Name: string = "";
    public Balance: number = 0;
    public RoleId: number = 3;
    public OrganizationInfoId: number = 0;
    public RoleName: string = "";
    public StatusName: String = "";

    public AccountGroupInfoExtras: AccountGroupInfoExtra[] = [];
    public CompanyName: string = "";
    public Email: string = "";
    public Phone: string = "";
    public ContactPerson: string = "";

    public WalletInfos: any[] = [];

    public getInfoValueByKey(infoEnumKey: eAccountGroupInformationKey) {
        var infoKey = InfoExtraUtility.convertEnumToString(eAccountGroupInformationKey, infoEnumKey);
        var info = this.AccountGroupInfoExtras.find((i) => i.InfoExtraKey == infoKey);
        if (info) {
            return info.InfoExtraValue;
        }
        return "";
    }

    public getInfoNumberByKey(infoEnumKey: eAccountGroupInformationKey): number {
        const infoKey = InfoExtraUtility.convertEnumToString(eAccountGroupInformationKey, infoEnumKey);
        const info = this.AccountGroupInfoExtras.find((i) => i.InfoExtraKey == infoKey);
        if (info) {
            return Number(info.InfoExtraValue); // ép kiểu về number
        }
        return 0;
    }

    public setInfoValueByKey(infoEnumKey: eAccountGroupInformationKey, infoValue: string | number) {
        const infoKey = InfoExtraUtility.convertEnumToString(eAccountGroupInformationKey, infoEnumKey);
        const info = this.AccountGroupInfoExtras.find((i) => i.InfoExtraKey === infoKey);

        const value = typeof infoValue === "number" ? infoValue.toString() : infoValue;

        if (info) {
            info.InfoExtraValue = value;
            info.UpdatedAt = new Date();
        } else {
            const newInfo = new AccountGroupInfoExtra();
            newInfo.InfoExtraKey = infoKey;
            newInfo.InfoExtraValue = value;
            this.AccountGroupInfoExtras.push(newInfo);
        }
    }

    public getExtras() {
    }

    public setExtras() {
        this.setInfoValueByKey(eAccountGroupInformationKey.SystemAccess, appStorageKeys.system_id);
    }

    shallowCopy(): AccountGroupInfo {
        var shallowObj = new AccountGroupInfo();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.Description = this.Description;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;

        shallowObj.AccountGroupInfoId = this.AccountGroupInfoId;
        shallowObj.Code = this.Code;
        shallowObj.Name = this.Name;
        shallowObj.Balance = this.Balance;
        shallowObj.RoleId = this.RoleId;
        shallowObj.OrganizationInfoId = this.OrganizationInfoId;
        shallowObj.CompanyName = this.CompanyName;
        shallowObj.Phone = this.Phone;
        shallowObj.Email = this.Email;
        shallowObj.ContactPerson = this.ContactPerson;

        this.AccountGroupInfoExtras.forEach((extra) => {
            shallowObj.AccountGroupInfoExtras.push(extra.shallowCopy());
        });

        return shallowObj;
    }

    copyData(obj: AccountGroupInfo) {
        if (obj == undefined) return;
        this.Active = obj.Active;
        this.Archive = obj.Archive;
        this.Description = obj.Description;
        this.CreatedAt = obj.CreatedAt;
        this.UpdatedAt = obj.UpdatedAt;

        this.AccountGroupInfoId = obj.AccountGroupInfoId;
        this.Code = obj.Code;
        this.Name = obj.Name;
        this.Balance = obj.Balance;
        this.RoleId = obj.RoleId;
        this.OrganizationInfoId = obj.OrganizationInfoId;
        this.CompanyName = obj.CompanyName;
        this.Email = obj.Email;
        this.Phone = obj.Phone;
        this.ContactPerson = obj.ContactPerson;

        this.AccountGroupInfoExtras.splice(0, this.AccountGroupInfoExtras.length);
        obj.AccountGroupInfoExtras.forEach((extra) => {
            this.AccountGroupInfoExtras.push(extra.shallowCopy());
        });
    }

    public getRole() {
        switch (this.RoleId) {
            case eRole.Admin:
                this.RoleName = "Admin";
                break;
            case eRole.Operator:
                this.RoleName = "Operator";
                break;
        }
        return this.RoleName;
    }

    public getRoleStyle() {
        switch (this.RoleId) {
            case eRole.Admin:
                return "border border-accent-600 text-accent-600 dark:border-accent-500 dark:text-accent-500";
            case eRole.Operator:
                return "border border-accent-600 text-accent-600 dark:border-accent-500 dark:text-accent-500";
        }
    }

    public getStatus() {
        if (this.Archive) {
            this.StatusName = "Deleted";
        } else {
            if (this.Active) {
                this.StatusName = "Active";
            } else {
                this.StatusName = "Inactive";
            }
        }
        return this.StatusName;
    }

    public getStatusStyle() {
        if (this.Archive) {
            return "bg-red-200 text-red-800 dark:bg-red-600 dark:text-red-50";
        } else {
            if (this.Active) {
                return "bg-green-200 text-green-800 dark:bg-green-600 dark:text-green-50";
            } else {
                return "bg-yellow-200 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-50";
            }
        }
    }
}
