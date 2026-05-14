export class Permission {
    public systemFunctionId: number;
    public parentId: number | null;
    public name: string;
    public canView: boolean;
    public canEdit: boolean;
    public canViewIndeterminate: boolean = false;
    public canEditIndeterminate: boolean = false;
}