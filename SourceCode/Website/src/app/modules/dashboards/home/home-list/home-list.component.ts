import { ChangeDetectionStrategy, Component, OnInit, ViewEncapsulation } from "@angular/core";
import { fuseAnimations } from "@fuse/animations";
import { SharedModule } from "app/shared/shared.module";
import { TranslocoService } from "@jsverse/transloco";

@Component({
    selector: "home-list",
    templateUrl: "./home-list.component.html",
    encapsulation: ViewEncapsulation.None,
    changeDetection: ChangeDetectionStrategy.OnPush,
    animations: fuseAnimations,
    standalone: true,
    imports: [SharedModule],
    styleUrls: ["./home-list.component.scss"],
})
export class HomeListComponent implements OnInit {
    constructor(private readonly _translocoService: TranslocoService) {}

    ngOnInit(): void {}
}
