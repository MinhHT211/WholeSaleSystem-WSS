export class InfoExtraUtility {
    static convertEnumToString(obj: any, key: number): string {
        for (const k in obj) {
            if (obj[k] == key.toString() && typeof k === "string") {
                // Tách theo dấu gạch dưới nhưng KHÔNG đổi hoa/thường
                const splitStr = k.split("_");

                // Ghép lại: từ nào thì chữ đầu viết hoa, còn lại giữ nguyên
                for (let i = 0; i < splitStr.length; i++) {
                    if (splitStr[i].length > 0) {
                        splitStr[i] = splitStr[i][0].toUpperCase() + splitStr[i].substring(1);
                    }
                }

                return splitStr.join("");
            }
        }

        return "";
    }


    static convertValueToArray(value: string): number[] {
        var arrayOutput: number[] = [];

        if (value != "") {
            var valueSplit = value.split(",").filter((x) => {
                return x != "";
            });

            valueSplit.forEach((output) => {
                try {
                    if (!isNaN(+output)) {
                        arrayOutput.push(+output);
                    }
                } catch {}
            });
        }
        return arrayOutput;
    }
}
