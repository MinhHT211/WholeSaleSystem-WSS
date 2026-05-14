import { Overlay, OverlayRef } from "@angular/cdk/overlay";
import { TemplatePortal } from "@angular/cdk/portal";
import { DatePipe, NgFor, NgIf, NgTemplateOutlet } from "@angular/common";
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, TemplateRef, ViewChild, ViewContainerRef, ViewEncapsulation } from "@angular/core";
import { MatButton, MatButtonModule } from "@angular/material/button";
import { MatIconModule } from "@angular/material/icon";
import { MatTooltipModule } from "@angular/material/tooltip";
import { Router } from "@angular/router";
import { AppStorageService } from "app/core/app-storage/app.storage";
import { ConfigService } from "app/core/configs/config.service";
import { Subject } from "rxjs";
import * as signalR from "@microsoft/signalr";
import { SignalRService } from "app/core/services/signalR/signalR.service";
import { MessagesService, NotificationMessage } from "./messages.service";

@Component({
    selector: "messages",
    templateUrl: "./messages.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    exportAs: "messages",
    standalone: true,
    imports: [MatButtonModule, NgIf, MatIconModule, MatTooltipModule, NgFor, NgTemplateOutlet, DatePipe],
})
export class MessagesComponent implements OnInit, OnDestroy {
    @ViewChild("messagesOrigin") private _messagesOrigin: MatButton;
    @ViewChild("messagesPanel") private _messagesPanel: TemplateRef<any>;

    messages: NotificationMessage[] = [];
    isOpening: boolean = false;
    unreadCount: number = 0;
    private notificationHubConnection: signalR.HubConnection = undefined;
    private _overlayRef: OverlayRef;
    private _unsubscribeAll: Subject<any> = new Subject<any>();

    /**
     * Constructor
     */
    constructor(
        private _changeDetectorRef: ChangeDetectorRef,
        private _router: Router,
        private _overlay: Overlay,
        private _storageService: AppStorageService,
        private _signalrService: SignalRService,
        private _configService: ConfigService,
        private _messagesService: MessagesService,
        private _viewContainerRef: ViewContainerRef,
    ) {}

    // -----------------------------------------------------------------------------------------------------
    // @ Lifecycle hooks
    // -----------------------------------------------------------------------------------------------------

    /**
     * On init
     */
    ngOnInit(): void {
        // Messages/notifications initialization - placeholder for future SignalR integration
    }

    /**
     * On destroy
     */
    ngOnDestroy(): void {
        // Unsubscribe from all subscriptions
        this._unsubscribeAll.next(null);
        this._unsubscribeAll.complete();

        // console.log("🚀 ~ MessagesComponent ~ ngOnDestroy ~ Stop SignalR")
        if (this.notificationHubConnection) {
            this.notificationHubConnection.stop();
        }

        // Dispose the overlay
        if (this._overlayRef) {
            this._overlayRef.dispose();
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Public methods
    // -----------------------------------------------------------------------------------------------------

    /**
     * Open the messages panel
     */
    openPanel(): void {
        // Return if the messages panel or its origin is not defined
        if (!this._messagesPanel || !this._messagesOrigin) {
            return;
        }

        // Create the overlay if it doesn't exist
        if (!this._overlayRef) {
            this._createOverlay();
        }

        // Attach the portal to the overlay
        this._overlayRef.attach(new TemplatePortal(this._messagesPanel, this._viewContainerRef));

        this.unreadCount = 0;

        this._changeDetectorRef.markForCheck();
    }

    /**
     * Close the messages panel
     */
    closePanel(): void {
        this.unreadCount = 0;

        this._changeDetectorRef.markForCheck();
        this._overlayRef.detach();
    }

    /**
     * Track by function for ngFor loops
     *
     * @param index
     * @param item
     */
    trackByFn(index: number, item: any): any {
        return item.id || index;
    }

    // -----------------------------------------------------------------------------------------------------
    // @ Private methods
    // -----------------------------------------------------------------------------------------------------
    /**
     * Create the overlay
     */
    private _createOverlay(): void {
        // Create the overlay
        this._overlayRef = this._overlay.create({
            hasBackdrop: true,
            backdropClass: "fuse-backdrop-on-mobile",
            scrollStrategy: this._overlay.scrollStrategies.block(),
            positionStrategy: this._overlay
                .position()
                .flexibleConnectedTo(this._messagesOrigin._elementRef.nativeElement)
                .withLockedPosition(true)
                .withPush(true)
                .withPositions([
                    {
                        originX: "start",
                        originY: "bottom",
                        overlayX: "start",
                        overlayY: "top",
                    },
                    {
                        originX: "start",
                        originY: "top",
                        overlayX: "start",
                        overlayY: "bottom",
                    },
                    {
                        originX: "end",
                        originY: "bottom",
                        overlayX: "end",
                        overlayY: "top",
                    },
                    {
                        originX: "end",
                        originY: "top",
                        overlayX: "end",
                        overlayY: "bottom",
                    },
                ]),
        });

        // Detach the overlay from the portal on backdrop click
        this._overlayRef.backdropClick().subscribe(() => {
            this._overlayRef.detach();
        });
    }

    ViewAllMessages() {
        this.closePanel();
        this._router.navigate(["/system/warning-signal"]);
    }

    downloadFile(filePath: string): void {
        this._messagesService.downloadFile(filePath);
    }
}
