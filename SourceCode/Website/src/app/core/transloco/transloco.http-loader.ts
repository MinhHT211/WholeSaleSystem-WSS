import { forkJoin, map, Observable } from "rxjs";

import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";

import { Resource } from "./resource.type";
import { Translation, TranslocoLoader } from "@jsverse/transloco";

@Injectable({ providedIn: "root" })
export class TranslocoHttpLoader implements TranslocoLoader {
    private _httpClient = inject(HttpClient);

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Get translation
     *
     * @param lang
     */
    getTranslation(lang: string): Observable<Translation> {
        let resources: Resource[] = [
            { prefix: "i18n/", suffix: ".json" },
            { prefix: "i18n/devextreme/", suffix: ".json" },
            { prefix: "i18n/auth/sign-in/", suffix: ".json" },
            { prefix: "i18n/auth/password-reset/", suffix: ".json" },

            //System
            { prefix: "i18n/management/account-group/", suffix: ".json" },
            { prefix: "i18n/management/account/", suffix: ".json" },
            { prefix: "i18n/management/organization/", suffix: ".json" },
            { prefix: "i18n/systems/version/", suffix: ".json" },
            { prefix: "i18n/systems/system-setting/", suffix: ".json" },
        ];

        var ret = forkJoin(
            resources.map((config: Resource) => {
                return this._httpClient.get<Translation>(`${config.prefix}${lang}${config.suffix}`);
            }),
        ).pipe(map((response: Translation[]) => this.mergeObjectsRecursively(response)));

        return ret;
    }

    mergeObjectsRecursively(objects: Translation[]): Translation {
        const mergedObject: Translation = {};

        for (const obj of objects) {
            for (const key in obj) {
                if (Object.prototype.hasOwnProperty.call(obj, key)) {
                    if (typeof obj[key] === "object" && obj[key] !== null) {
                        mergedObject[key] = this.mergeObjectsRecursively([mergedObject[key], obj[key]]);
                    } else {
                        mergedObject[key] = obj[key];
                    }
                }
            }
        }
        return mergedObject;
    }
}
