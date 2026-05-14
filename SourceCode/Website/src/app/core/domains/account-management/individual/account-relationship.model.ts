
import { BaseModel } from "../../base.model";
import { AccountInfo } from "./account.model";
import { AccountGroupInfo } from "./account-group.model";

export class AccountRelationship extends BaseModel {
    public AccountRelationshipId: number = 0;
    public AccountGroupInfoId: number = 0;
    public AccountInfoId: number = 0;
    public MaturityDate: Date;
    public AccountInfo: AccountInfo;
    public AccountGroupInfo: AccountGroupInfo;

    shallowCopy(): AccountRelationship {
        var shallowObj = new AccountRelationship();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;
        shallowObj.Description = this.Description;

        shallowObj.AccountRelationshipId = this.AccountRelationshipId;
        shallowObj.AccountGroupInfoId = this.AccountGroupInfoId;
        shallowObj.AccountInfoId = this.AccountInfoId;
        shallowObj.MaturityDate = this.MaturityDate;
        shallowObj.AccountInfo = this.AccountInfo;
        shallowObj.AccountGroupInfo = this.AccountGroupInfo;
        return shallowObj;
    }
}
