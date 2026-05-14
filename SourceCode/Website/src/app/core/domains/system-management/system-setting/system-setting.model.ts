import { BaseModel } from "../../base.model";

export class SystemSetting extends BaseModel {
    public SystemSettingId: number = 0;
    public ConfigKey: string = "";
    public ConfigValue: string = "";
    public ConfigGroup: string = "";
    public Description: string = "";

    shallowCopy(): SystemSetting {
        var shallowObj = new SystemSetting();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.Description = this.Description;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;

        shallowObj.SystemSettingId = this.SystemSettingId;
        shallowObj.ConfigKey = this.ConfigKey;
        shallowObj.ConfigValue = this.ConfigValue;
        shallowObj.ConfigGroup = this.ConfigGroup;

        return shallowObj;
    }

    copyData(obj: SystemSetting) {
        if (obj == undefined) return;
        this.Active = obj.Active;
        this.Archive = obj.Archive;
        this.Description = obj.Description;
        this.CreatedAt = obj.CreatedAt;
        this.UpdatedAt = obj.UpdatedAt;

        this.SystemSettingId = obj.SystemSettingId;
        this.ConfigKey = obj.ConfigKey;
        this.ConfigValue = obj.ConfigValue;
        this.ConfigGroup = obj.ConfigGroup;
    }
}

