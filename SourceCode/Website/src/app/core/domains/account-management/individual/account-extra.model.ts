import { BaseModel } from "../../base.model";

export class AccountInfoExtra extends BaseModel {
    public AccountInfoExtraId: number = 0;
    public AccountInfoId: number = 0;
    public InfoExtraKey: string = "";
    public InfoExtraValue: string = "";

    shallowCopy(): AccountInfoExtra {
        var shallowObj = new AccountInfoExtra();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;
        shallowObj.Description = this.Description;

        shallowObj.AccountInfoExtraId = this.AccountInfoExtraId;
        shallowObj.AccountInfoId = this.AccountInfoId;
        shallowObj.InfoExtraKey = this.InfoExtraKey;
        shallowObj.InfoExtraValue = this.InfoExtraValue;

        return shallowObj;
    }
}
