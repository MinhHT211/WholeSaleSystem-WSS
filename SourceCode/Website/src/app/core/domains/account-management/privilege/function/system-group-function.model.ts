import { BaseModel } from "../../../base.model";
import { SystemFunction } from "./system-function.model";

export class SystemGroupFunction extends BaseModel {
    public SystemGroupFunctionId: number = 0;
    public Name: string = "";
    public Level: number = 0;
    public Icon: string = "";
    public SystemFunctions: SystemFunction[] = [];
}
