import { BaseModel } from "app/core/domains/base.model";

export class SystemFunction extends BaseModel {
    public SystemFunctionId: number = 0;
    public SystemGroupFunctionId: number = 0;
    public Name: string = "";
    public Level: number = 0;
    public Icon: string = "";
    public Route: string = "";
    public GroupName: string = "";
}
