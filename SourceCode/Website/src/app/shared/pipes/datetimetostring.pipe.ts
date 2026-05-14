import { Pipe, PipeTransform } from "@angular/core";

@Pipe({ name: "datetimeToString", pure: false, standalone: true })
export class DateTimeToStringPipe implements PipeTransform {
    transform(date: Date) {
        var output = this.pad(date.getDate(), 2) + "-" + this.pad(date.getMonth() + 1, 2) + "-" + date.getFullYear() + " " + this.pad(date.getHours(), 2) + ":" + this.pad(date.getMinutes(), 2) + ":" + this.pad(date.getSeconds(), 2) + " (UTC+7)";

        return output;
    }

    pad(num, size) {
        num = num.toString();
        while (num.length < size) num = "0" + num;
        return num;
    }
}
