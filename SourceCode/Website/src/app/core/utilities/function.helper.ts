export class FunctionHelper {
    static stringDivider(str, width, spaceReplacer) {
        if (str.length > width) {
            let p = width;
            while (p > 0 && str[p] != " " && str[p] != "-") {
                p--;
            }
            if (p > 0) {
                let left;
                if (str.substring(p, p + 1) == "-") {
                    left = str.substring(0, p + 1);
                } else {
                    left = str.substring(0, p);
                }
                const right = str.substring(p + 1);
                return left + spaceReplacer + this.stringDivider(right, width, spaceReplacer);
            }
        }
        return str;
    }

    static stringTrunc(str, length) {
        return str.length > length ? str.substring(0, length - 1) + "..." : str;
    }

    static arrayUnique(array) {
        var a = array.concat();
        for (var i = 0; i < a.length; ++i) {
            for (var j = i + 1; j < a.length; ++j) {
                if (a[i] === a[j]) a.splice(j--, 1);
            }
        }

        return a;
    }
}
