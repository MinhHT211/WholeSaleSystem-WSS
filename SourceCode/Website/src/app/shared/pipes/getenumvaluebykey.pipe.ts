import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'getEnumValueByKey' })
export class GetEnumValueByKeyPipe implements PipeTransform {
    constructor() {}

    transform(obj: any, key: number): any {
        for (var k in obj) {
            if (obj[k] == key.toString() && typeof k === 'string') {
                var splitStr = k.toLocaleLowerCase().split('_');
                for (var i = 0; i < splitStr.length; i++) {
                    splitStr[i] = splitStr[i].charAt(0).toUpperCase() + splitStr[i].substring(1);
                }

                return splitStr.join('');
            }
        }

        return '';
    }
}
