import { InfoExtraUtility } from "app/core/utilities/infoextra.utility";

import { BaseModel } from "../../base.model";
import { eSystemInformationKey } from "app/core/enums/system-information-key.enum";

export class SystemInfo extends BaseModel {
    public SystemInfoId: number = 0;
    public Name: string = "";
    public SystemInfoExtras: SystemInfoExtra[] = [];

    public getInfoValueByKey(infoEnumKey: eSystemInformationKey) {
        var infoKey = InfoExtraUtility.convertEnumToString(eSystemInformationKey, infoEnumKey);
        var info = this.SystemInfoExtras.find((i) => i.InfoExtraKey == infoKey);
        if (info) {
            return info.InfoExtraValue;
        }
        return "";
    }
}

export class SystemInfoExtra extends BaseModel {
    public SystemInfoId: number = 0;
    public SystemInfoExtraId: number = 0;
    public InfoExtraKey: string = "";
    public InfoExtraValue: string = "";
}
