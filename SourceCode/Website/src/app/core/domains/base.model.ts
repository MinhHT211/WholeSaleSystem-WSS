export class BaseModel {
    public Active: boolean = true;
    public Archive: boolean = false;
    public Description: string = "";
    public CreatedAt: Date = BaseModel.nowDisplay();
    public UpdatedAt: Date = BaseModel.nowDisplay();

    /** Returns current UTC time as a local Date (strips timezone offset),
     *  consistent with parseLocalIso so new unsaved items display the same
     *  way as server-returned UTC datetimes. */
    static nowDisplay(): Date {
        const s = new Date().toISOString().slice(0, 19); // e.g. "2026-03-10T08:00:00"
        const [y, m, d, hh, mm, ss] = s.split(/[-T:]/);
        return new Date(+y, +m - 1, +d, +hh, +mm, +ss);
    }

    public parseLocalIso(s: string | Date): Date {
        if (s instanceof Date) return s;
        const [y, m, d, hh, mm, ss] = (s as string).split(/[-T:.]/);
        return new Date(+y, +m - 1, +d, +hh, +mm, +ss);
    }
}
