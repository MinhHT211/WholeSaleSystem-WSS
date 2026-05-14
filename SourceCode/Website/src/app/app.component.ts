import { Component, OnInit, OnDestroy } from "@angular/core";
import { RouterOutlet } from "@angular/router";

import { SharedModule } from "./shared/shared.module";
import { locale, loadMessages } from "devextreme/localization";
import { HttpClient } from "@angular/common/http";
import { TranslocoService } from "@jsverse/transloco";
import { Subject, forkJoin, takeUntil } from "rxjs";
import { AppStorageService } from "./core/app-storage/app.storage";

@Component({
    selector: "app-root",
    templateUrl: "./app.component.html",
    styleUrls: ["./app.component.scss"],
    standalone: true,
    imports: [RouterOutlet, SharedModule],
})
export class AppComponent implements OnInit, OnDestroy {
    private _unsubscribeAll = new Subject<void>();

    /**
     * Constructor
     */
    constructor(
        private http: HttpClient,
        private _translocoService: TranslocoService,
        private _appStorageService: AppStorageService,
    ) {}

    ngOnInit(): void {
        forkJoin({
            vi: this.http.get<any>("/i18n/devextreme/vi.json"),
            en: this.http.get<any>("/i18n/devextreme/en.json"),
        }).subscribe(({ vi, en }) => {
            loadMessages(vi);
            loadMessages(en);

            const currentLang = this._translocoService.getActiveLang();
            locale(currentLang);
        });

        this._translocoService.langChanges$
            .pipe(takeUntil(this._unsubscribeAll))
            .subscribe((lang) => {
                locale(lang);
            });
    }

    ngOnDestroy(): void {
        this._unsubscribeAll.next();
        this._unsubscribeAll.complete();
    }
}
