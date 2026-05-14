import { AuthService } from "app/core/auth/auth.service";
import { NavigationService } from "app/core/services/navigation/navigation.service";
import { Navigation } from "app/core/services/navigation/navigation.types";
import { MessagesComponent } from "app/layout/common/messages/messages.component";
import { NotificationsComponent } from "app/layout/common/notifications/notifications.component";
import { QuickChatComponent } from "app/layout/common/quick-chat/quick-chat.component";
import { SearchComponent } from "app/layout/common/search/search.component";
import { ShortcutsComponent } from "app/layout/common/shortcuts/shortcuts.component";
import { UserComponent } from "app/layout/common/user/user.component";
import { filter, Subject, takeUntil } from "rxjs";

import { CommonModule, NgIf } from "@angular/common";
import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChild, ViewEncapsulation } from "@angular/core";
import { MatButtonModule } from "@angular/material/button";
import { MatIconModule } from "@angular/material/icon";
import { ActivatedRoute, ActivatedRouteSnapshot, NavigationEnd, Router, RouterOutlet } from "@angular/router";
import { FuseFullscreenComponent } from "@fuse/components/fullscreen";
import { FuseLoadingBarComponent } from "@fuse/components/loading-bar";
import { FuseNavigationService, FuseVerticalNavigationComponent } from "@fuse/components/navigation";
import { FuseMediaWatcherService } from "@fuse/services/media-watcher";
import { TruncatePipe } from "app/shared/pipes/truncatetext.pipe";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { SharedModule } from "app/shared/shared.module";

type Crumb = { label: string; url: string };

@Component({
    selector: "dense-layout",
    templateUrl: "./dense.component.html",
    encapsulation: ViewEncapsulation.None,
    standalone: true,
    imports: [FuseLoadingBarComponent, FuseVerticalNavigationComponent, MatButtonModule, MatIconModule, FuseFullscreenComponent, MessagesComponent, UserComponent, NgIf, RouterOutlet, TruncatePipe, SharedModule],
})
export class DenseLayoutComponent implements OnInit, AfterViewInit, OnDestroy {
    @ViewChild("sideNav", { read: ElementRef }) sideNavEl?: ElementRef<HTMLElement>;

    isScreenSmall: boolean;
    isCollapsed: boolean = false;
    navigation: Navigation;
    navigationAppearance: "default" | "dense" = "dense";
    private _unsubscribeAll: Subject<any> = new Subject<any>();
    public logoUrl: string = "";
    public crumbs: Crumb[] = [];

    /**
     * Constructor
     */
    constructor(
        private _router: Router,
        private _activatedRoute: ActivatedRoute,
        private _storageService: AppStorageService,
        private _navigationService: NavigationService,
        private _authService: AuthService,
        private _fuseMediaWatcherService: FuseMediaWatcherService,
        private _fuseNavigationService: FuseNavigationService,
    ) {
        this._router.events.pipe(filter((e) => e instanceof NavigationEnd)).subscribe(() => {
            this.crumbs = this.buildCrumbs(this._activatedRoute.root);
        });
        // Lần đầu load
        this.crumbs = this.buildCrumbs(this._activatedRoute.root);
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Accessors
    // -----------------------------------------------------------------------------------------------------

    /**
     * Getter for current year
     */
    get currentYear(): number {
        return new Date().getFullYear();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    /**
     * On init
     */
    ngOnInit(): void {
        this.logoUrl = this._storageService.logoDefault;

        // Subscribe to navigation data
        this._navigationService.navigation$.pipe(takeUntil(this._unsubscribeAll)).subscribe((navigation: Navigation) => {
            this.navigation = navigation;
        });

        // Subscribe to media changes
        this._fuseMediaWatcherService.onMediaChange$.pipe(takeUntil(this._unsubscribeAll)).subscribe(({ matchingAliases }) => {
            // Check if the screen is small
            this.isScreenSmall = !matchingAliases.includes("md");

            // Change the navigation appearance
            this.navigationAppearance = this.isScreenSmall ? "default" : "dense";
        });
    }

    /**
     * After view init
     */
    ngAfterViewInit(): void {}

    /**
     * On destroy
     */
    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Toggle navigation
     *
     * @param name
     */
    toggleNavigation(name: string): void {
        // Get the navigation
        const navigation = this._fuseNavigationService.getComponent<FuseVerticalNavigationComponent>(name);

        if (navigation) {
            // Toggle the opened status
            navigation.toggle();
        }
    }

    /**
     * Toggle the navigation appearance
     */
    toggleNavigationAppearance(): void {
        this.navigationAppearance = this.navigationAppearance === "default" ? "dense" : "default";

        this.isCollapsed = !this.isCollapsed;
    }

    GetDisplayName() {
        return this._storageService.displayname;
    }

    private buildCrumbs(route: ActivatedRoute, url: string = "", acc: Crumb[] = []): Crumb[] {
        if (!route) return acc;

        const rc = route.routeConfig;
        const rcPath = rc?.path ?? "";
        const isEmptyPath = !rcPath;

        // 1) Segment từ routeConfig (có thay :param)
        const segFromConfig = isEmptyPath
            ? ""
            : rcPath
                  .split("/")
                  .map((p) => (p.startsWith(":") ? route.snapshot.params[p.slice(1)] : p))
                  .join("/");

        // 2) Fallback: nếu routeConfig rỗng, lấy segment thực tế từ snapshot.url
        const segFromSnapshot = route.snapshot.url.map((s) => s.path).join("/"); // vd: 'account-group-management'

        const seg = segFromConfig || segFromSnapshot;

        // Build nextUrl
        let nextUrl = url;
        if (seg) nextUrl = `${url}/${seg}`;

        // Lấy label: ưu tiên data.breadcrumb, nếu không có thì format từ seg
        let label: string | undefined = route.snapshot.data?.["breadcrumb"];
        if (!label && seg) {
            label = this.pretty(seg); // hoặc giữ nguyên seg nếu bạn đang transloco key ở template
        }

        // Push crumb: crumb đầu tiên không có URL
        if (label) {
            const isFirst = acc.length === 0;
            const effectiveUrl = isFirst ? "" : nextUrl;

            const last = acc[acc.length - 1];
            const dup = last && last.label === label && last.url === effectiveUrl;
            if (!dup) {
                acc.push({ label, url: effectiveUrl });
            }
        }

        // Đệ quy xuống child (primary)
        if (route.firstChild) {
            return this.buildCrumbs(route.firstChild, nextUrl, acc);
        }
        return acc;
    }

    // 'account-group-management' -> 'Account Group Management'
    private pretty(segment: string): string {
        return segment;
        // return segment
        //     .split("-")
        //     .filter(Boolean)
        //     .map((w) => w[0]?.toUpperCase() + w.slice(1))
        //     .join(" ");
    }
}
