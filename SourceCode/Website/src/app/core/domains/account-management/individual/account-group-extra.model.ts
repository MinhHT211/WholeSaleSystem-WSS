import { BaseModel } from "../../base.model";

export class AccountGroupInfoExtra extends BaseModel {
    public AccountGroupInfoExtraId: number = 0;
    public AccountGroupId: number = 0;
    public InfoExtraKey: string = "";
    public InfoExtraValue: string = "";

    shallowCopy(): AccountGroupInfoExtra {
        var shallowObj = new AccountGroupInfoExtra();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;
        shallowObj.Description = this.Description;

        shallowObj.AccountGroupId = this.AccountGroupId;
        shallowObj.AccountGroupInfoExtraId = this.AccountGroupInfoExtraId;
        shallowObj.InfoExtraKey = this.InfoExtraKey;
        shallowObj.InfoExtraValue = this.InfoExtraValue;

        return shallowObj;
    }
}