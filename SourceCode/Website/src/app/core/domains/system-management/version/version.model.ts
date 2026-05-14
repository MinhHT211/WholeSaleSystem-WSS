import { BaseModel } from "../../base.model";

export class VersionInfo extends BaseModel {
    public VersionInfoId: number = 0;
    public Major: number = 0;
    public Minor: number = 0;
    public Patch: number = 0;
    public ReleaseNote: string = "";
    public ReleaseDate: string = "";

    shallowCopy(): VersionInfo {
        const shallowObj = new VersionInfo();

        shallowObj.Active = this.Active;
        shallowObj.Archive = this.Archive;
        shallowObj.CreatedAt = this.CreatedAt;
        shallowObj.UpdatedAt = this.UpdatedAt;
        shallowObj.VersionInfoId = this.VersionInfoId;
        shallowObj.Major = this.Major;
        shallowObj.Minor = this.Minor;
        shallowObj.Patch = this.Patch;
        shallowObj.ReleaseNote = this.ReleaseNote;
        shallowObj.ReleaseDate = this.ReleaseDate;

        return shallowObj;
    }

    copyData(obj: VersionInfo): void {
        if (obj == undefined) return;

        this.Active = obj.Active;
        this.Archive = obj.Archive;
        this.CreatedAt = obj.CreatedAt;
        this.UpdatedAt = obj.UpdatedAt;
        this.VersionInfoId = obj.VersionInfoId;
        this.Major = obj.Major;
        this.Minor = obj.Minor;
        this.Patch = obj.Patch;
        this.ReleaseNote = obj.ReleaseNote;
        this.ReleaseDate = obj.ReleaseDate;
    }
}