export class DateTimeHelper {
    static dateTimeToString(date: Date): string {
        var output = this.pad(date.getDate(), 2) + "-" + this.pad(date.getMonth() + 1, 2) + "-" + date.getFullYear() + " " + this.pad(date.getHours(), 2) + ":" + this.pad(date.getMinutes(), 2) + ":" + this.pad(date.getSeconds(), 2) + " (UTC+7)";

        return output;
    }

    static dateTimeToStringValue(date: Date): string {
        var output = date.getFullYear() + "-" + this.pad(date.getMonth() + 1, 2) + "-" + this.pad(date.getDate(), 2) + " " + this.pad(date.getHours(), 2) + ":" + this.pad(date.getMinutes(), 2) + ":" + this.pad(date.getSeconds(), 2);

        return output;
    }

    static dateToStringValue(date: Date): string {
        var output = this.pad(date.getDate(), 2) + "/" + this.pad(date.getMonth() + 1, 2) + "/" + date.getFullYear();

        return output;
    }

    static dateToReportName(date: Date): string {
        var output = date.getFullYear() + "-" + this.pad(date.getMonth() + 1, 2) + "-" + this.pad(date.getDate(), 2);

        return output;
    }

    static stringValueToDateTime(str: string): Date {
        var [dateComponents, timeComponents] = str.split(" ");
        var [year, month, day] = dateComponents.split("-");
        var [hours, minutes, seconds] = timeComponents.split(":");

        var date = new Date(+year, +month - 1, +day, +hours, +minutes, +seconds);
        return date;
    }

    static stringValueToDate(str: string): Date {
        var [day, month, year] = str.split("/");

        var date = new Date(+year, +month - 1, +day);
        return date;
    }

    static pad(num, size) {
        num = num.toString();
        while (num.length < size) num = "0" + num;
        return num;
    }

    static addHoursToDate(objDate: Date, intHours) {
        var addMlSeconds = intHours * 60 * 60 * 1000;
        var newDateObj = new Date(objDate.getTime() + addMlSeconds);

        return newDateObj;
    }

    static addMinutesToDate(objDate: Date, intMinutes) {
        var addMlSeconds = intMinutes * 1 * 60 * 1000;
        var newDateObj = new Date(objDate.getTime() + addMlSeconds);

        return newDateObj;
    }

    static calculateMinutesBetween2Date(fromDate: Date, toDate: Date) {
        // Calculate the difference in milliseconds between the two provided dates and convert it to seconds
        var diffMs = (toDate.getTime() - fromDate.getTime()) / 1000;

        // Convert the difference from seconds to minutes
        var diffMins = diffMs / 60;

        return Math.abs(Math.round(diffMins));
    }

    static calculateDaysBetween2Date(fromDate: Date, toDate: Date) {
        // Calculate the difference in
        // milliseconds between the two dates
        var differenceInMs: number = Math.abs(toDate.getTime() - fromDate.getTime());

        // Define the number of milliseconds in a day
        var millisecondsInDay: number = 1000 * 60 * 60 * 24;

        // Calculate the difference in days by
        // dividing the difference in milliseconds by
        // milliseconds in a day
        var differenceInDays: number = Math.floor(differenceInMs / millisecondsInDay);

        return differenceInDays;
    }

    static calculateHoursBetween2Date(fromDate: Date, toDate: Date) {
        // Calculate the difference in
        // milliseconds between the two dates
        var differenceInMs: number = Math.abs(toDate.getTime() - fromDate.getTime());

        // Define the number of milliseconds in a hour
        var millisecondsInHour: number = 1000 * 60 * 60;

        // Calculate the difference in days by
        // dividing the difference in milliseconds by
        // milliseconds in a hour
        var differenceInHours: number = Math.floor(differenceInMs / millisecondsInHour);

        return differenceInHours;
    }

    static calculateCeilHoursBetween2Date(fromDate: Date, toDate: Date) {
        // Calculate the difference in
        // milliseconds between the two dates
        var differenceInMs: number = Math.abs(toDate.getTime() - fromDate.getTime());

        // Define the number of milliseconds in a hour
        var millisecondsInHour: number = 1000 * 60 * 60;

        // Calculate the difference in days by
        // dividing the difference in milliseconds by
        // milliseconds in a hour
        var differenceInHours: number = Math.ceil(differenceInMs / millisecondsInHour);

        return differenceInHours;
    }

    static calculateWeeksBetween2Date(startDate: Date, endDate: Date) {
        const utcStartTime = Date.UTC(startDate.getUTCFullYear(), startDate.getUTCMonth(), startDate.getUTCDate());
        const utcEndTime = Date.UTC(endDate.getUTCFullYear(), endDate.getUTCMonth(), endDate.getUTCDate());
        const timeDifference = Math.abs(utcEndTime - utcStartTime);
        const weeks = Math.ceil(timeDifference / (1000 * 60 * 60 * 24 * 7)) + 1;

        return weeks;
    }

    static getStartOfWeek(processingDate: Date) {
        var d = new Date(processingDate);
        var day = d.getDay(),
            diff = d.getDate() - day + (day == 0 ? -6 : 1); // adjust when day is sunday
        return new Date(processingDate.setDate(diff));
    }

    static isValidDate(stringDate) {
        return !isNaN(Date.parse(stringDate));
    }

    static GetPlayingTime(startDate: Date, endDate: Date) {
        let diffMs = Math.abs(startDate.getTime() - endDate.getTime()); // milliseconds
        if(diffMs < 0) return "0 giờ, 0 phút";
        let diffHrs = Math.floor(diffMs / (1000 * 60 * 60)); // hours
        let diffMins = Math.round((diffMs - (diffHrs * 1000 * 60 * 60))/(1000 * 60)); // minutes
        return diffHrs + " giờ, " + diffMins + "phút";
    }

    static CompareDateOnly(date1: Date, date2: Date) {
        var tmpDate1 = new Date(date1);
        tmpDate1.setHours(0, 0, 0, 0);

        //to compare with the current time
        var tmpDate2 = new Date(date2);
        tmpDate2.setHours(0, 0, 0, 0);
        return tmpDate1.getTime() - tmpDate2.getTime();
    }

    static CompareTimeOnly(date1: Date, date2: Date) {
        var tmpDate1 = new Date();
        tmpDate1.setHours(date1.getHours(), date1.getMinutes(), 0, 0);

        //to compare with the current time
        var tmpDate2 = new Date(tmpDate1);
        tmpDate2.setHours(date2.getHours(), date2.getMinutes(), 0, 0);
        return tmpDate1.getTime() - tmpDate2.getTime();
    }
}
