import { BaseModel } from "../../base.model";
import Guid from "devextreme/core/guid";
import { AccountInfoExtra } from "./account-extra.model";
import { AccountRelationship } from "./account-relationship.model";
import { eAccountInformationKey } from "app/core/enums/account-management/enum-account-information-key.enum";
import { InfoExtraUtility } from "app/core/utilities/infoextra.utility";
import { AccountGroupInfo } from "./account-group.model";
import { eRole } from "app/core/enums/account-management/enum-role.enum";

export class AccountInfo extends BaseModel {
    public AccountInfoId: number = 0;
    public AccountGUID: string = new Guid().toString();
    public Username: string = "";
    public Password: string = "";
    public ConfirmPassword: string = "";
    public DateOfBirth: Date = new Date();
    public OrganizationInfoId: number = 0;
    public StatusName: String = "";

    public AccountInfoExtras: AccountInfoExtra[] = [];
    public FullName: string = "";
    public Address: string = "";
    public Email: string = "";
    public Phone: string = "";
    public Gender: string = "";
    public IsChangePassword: boolean = false;

    public AccountRelationships: AccountRelationship[] = [];
    public idAccountGroupInRelationship: number[] = [];
    public AccountGroups: number[] = [];
    public AccountGroupsName: string = "";
    public AccountGroupRoleId: number = 0;
    public AccountGroupRoleName: string = "";

    public getInfoValueByKey(infoEnumKey: eAccountInformationKey) {
        var infoKey = InfoExtraUtility.convertEnumToString(eAccountInformationKey, infoEnumKey);
        var info = this.AccountInfoExtras.find((i) => i.InfoExtraKey == infoKey);
        if (info) {
            return info.InfoExtraValue;
        }
        return "";
    }

    public getInfoBoolByKey(infoEnumKey: eAccountInformationKey, defaultValue = false): boolean {
        const infoKey = InfoExtraUtility.convertEnumToString(eAccountInformationKey, infoEnumKey);
        const info = this.AccountInfoExtras.find(i => i.InfoExtraKey === infoKey);
        if (!info || info.InfoExtraValue == null) return defaultValue;

        const v: any = info.InfoExtraValue;

        // đã là boolean
        if (typeof v === 'boolean') return v;

        // số: 0 -> false, khác 0 -> true
        if (typeof v === 'number') return v !== 0;

        // chuỗi: xử lý phổ biến
        if (typeof v === 'string') {
            const s = v.trim().toLowerCase();
            if (['true', '1', 'yes', 'y', 'on'].includes(s))  return true;
            if (['false', '0', 'no', 'n', 'off'].includes(s)) return false;
        }

        return defaultValue;
    }

    public setInfoValueByKey(infoEnumKey: eAccountInformationKey, infoValue: string | number | boolean) {
        const infoKey = InfoExtraUtility.convertEnumToString(eAccountInformationKey, infoEnumKey);
        const info = this.AccountInfoExtras.find((i) => i.InfoExtraKey === infoKey);

        let value: string;

        if (typeof infoValue === "number") {
            value = infoValue.toString();
        } else if (typeof infoValue === "boolean") {
            value = infoValue ? "True" : "False";  // chuẩn hóa
        } else {
            value = infoValue;
        }

        if (info) {
            info.InfoExtraValue = value;
            info.UpdatedAt = new Date();
        } else {
            const newInfo = new AccountInfoExtra();
            newInfo.InfoExtraKey = infoKey;
            newInfo.InfoExtraValue = value;
            newInfo.UpdatedAt = new Date();
            this.AccountInfoExtras.push(newInfo);
        }
    }


    public getExtras(){
        this.FullName = this.getInfoValueByKey(eAccountInformationKey.FullName);
        this.Address = this.getInfoValueByKey(eAccountInformationKey.Address);
        this.Email = this.getInfoValueByKey(eAccountInformationKey.Email);
        this.Phone = this.getInfoValueByKey(eAccountInformationKey.Phone);
        this.Gender = this.getInfoValueByKey(eAccountInformationKey.Gender);
        this.IsChangePassword = this.getInfoBoolByKey(eAccountInformationKey.IsChangePassword);
    }

    public setExtras(){
        this.setInfoValueByKey(eAccountInformationKey.FullName, this.FullName);
        this.setInfoValueByKey(eAccountInformationKey.Address, this.Address);
        this.setInfoValueByKey(eAccountInformationKey.Email, this.Email);
        this.setInfoValueByKey(eAccountInformationKey.Phone, this.Phone);
        this.setInfoValueByKey(eAccountInformationKey.Gender, this.Gender);
        this.setInfoValueByKey(eAccountInformationKey.IsChangePassword, this.IsChangePassword);
    }   

    public getAccountRelationship(){
        this.AccountRelationships.forEach(rl => {
            this.idAccountGroupInRelationship.push(rl.AccountGroupInfoId);
        })
    }

    public populateValuesFromGroup() {
        //Add and delete relationship
        this.AccountRelationships.forEach((relationship) => {
            this.idAccountGroupInRelationship.push(relationship.AccountGroupInfoId);
        });
        //Delete
        this.idAccountGroupInRelationship = this.idAccountGroupInRelationship.filter((item) => !this.AccountGroups.includes(item));
        this.idAccountGroupInRelationship.forEach((x) => {
            this.AccountRelationships = this.AccountRelationships.filter((relationship) => relationship.AccountGroupInfoId != x);
        });
        //Add
        this.AccountGroups.forEach((x) => {
            var checkRelationshipExisting = this.AccountRelationships.find((relationship) => relationship.AccountGroupInfoId == x);
            if (checkRelationshipExisting == null) {
                var newRelationship = new AccountRelationship();
                newRelationship.AccountGroupInfoId = x;
                newRelationship.AccountInfoId = this.AccountInfoId;

                this.AccountRelationships.push(newRelationship);
            }
        });
    }

    public populateAccountGroups(groups: AccountGroupInfo[]) {
        this.AccountGroupsName = "";
        var accountGroups = [];
        this.AccountRelationships.forEach((r) => {
            var group = groups.find((g) => g.AccountGroupInfoId == r.AccountGroupInfoId);
            if (group) {
                accountGroups.push(group.Name);
                this.AccountGroups.push(group.AccountGroupInfoId);
                this.AccountGroupRoleId = group.RoleId;
                r.AccountGroupInfo = group;
            }
        });
        // Sắp xếp theo thứ tự bảng chữ cái trước khi tạo chuỗi
        accountGroups.sort((a, b) => a.localeCompare(b));

        this.AccountGroupsName = accountGroups.join(" | ");
    }

    shallowCopy(): AccountInfo {
        var shallowObj = new AccountInfo();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.Description = this.Description;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;

        shallowObj.AccountInfoId = this.AccountInfoId;
        shallowObj.AccountGUID = this.AccountGUID;
        shallowObj.Username = this.Username;
        shallowObj.Password = this.Password;
        shallowObj.OrganizationInfoId = this.OrganizationInfoId;

        this.AccountInfoExtras.forEach((extra) => {
            shallowObj.AccountInfoExtras.push(extra.shallowCopy());
        });

        shallowObj.FullName = this.FullName;
        return shallowObj;
    }

    copyData(obj: AccountInfo) {
        if (obj == undefined) return;
        this.Active = obj.Active;
        this.Archive = obj.Archive;
        this.Description = obj.Description;
        this.CreatedAt = obj.CreatedAt;
        this.UpdatedAt = obj.UpdatedAt;

        this.AccountInfoId = obj.AccountInfoId;
        this.AccountGUID = obj.AccountGUID;
        this.Username = obj.Username;
        this.Password = obj.Password;
        this.OrganizationInfoId = obj.OrganizationInfoId;

        this.FullName = obj.FullName;

        this.AccountInfoExtras.splice(0, this.AccountInfoExtras.length);
        obj.AccountInfoExtras.forEach((extra) => {
            this.AccountInfoExtras.push(extra.shallowCopy());
        });
    }

    public getRole() {
        switch (this.AccountGroupRoleId) {
            case eRole.Admin:
                this.AccountGroupRoleName = "Admin";
                break;
            case eRole.Operator:
                this.AccountGroupRoleName = "Operator";
                break;
        }
        return this.AccountGroupRoleName;
    }

    public getRoleStyle() {
        switch (this.AccountGroupRoleId) {
            case eRole.Admin:
                return "border border-accent-600 text-accent-600 dark:border-accent-500 dark:text-accent-500";
            case eRole.Operator:
                return "border border-accent-600 text-accent-600 dark:border-accent-500 dark:text-accent-500";
        }
    }

    public getStatus() {
        if(this.Archive){
            this.StatusName = "Deleted";
        } else{
            if(this.Active){
                this.StatusName = "Active";
            } else{
                this.StatusName = "Inactive";
            }
        } 
        return this.StatusName;
    }

    public getStatusStyle() {
        if(this.Archive){
            return "bg-red-200 text-red-800 dark:bg-red-600 dark:text-red-50";
        } else{
            if(this.Active){
                return "bg-green-200 text-green-800 dark:bg-green-600 dark:text-green-50";
            } else{
            return "bg-yellow-200 text-yellow-800 dark:bg-yellow-600 dark:text-yellow-50";
            }
        } 
    }
}
