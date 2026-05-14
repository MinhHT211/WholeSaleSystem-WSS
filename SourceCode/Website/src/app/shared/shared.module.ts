import {
    DxAccordionModule,
    DxAutocompleteModule,
    DxButtonModule,
    DxCardViewComponent,
    DxCardViewModule,
    DxCheckBoxModule,
    DxColorBoxModule,
    DxDataGridModule,
    DxDateBoxModule,
    DxDateRangeBoxModule,
    DxDrawerModule,
    DxDropDownBoxModule,
    DxDropDownButtonModule,
    DxFileUploaderModule,
    DxFormModule,
    DxHtmlEditorModule,
    DxListModule,
    DxLoadPanelModule,
    DxMapModule,
    DxNumberBoxModule,
    DxPopupModule,
    DxRadioGroupModule,
    DxScrollViewModule,
    DxSelectBoxModule,
    DxSliderModule,
    DxSwitchModule,
    DxTabPanelModule,
    DxTagBoxModule,
    DxTextAreaModule,
    DxTextBoxModule,
    DxToolbarModule,
    DxTreeListModule,
    DxTreeViewModule,
} from "devextreme-angular";

import { CommonModule, DatePipe } from "@angular/common";
import { NgModule } from "@angular/core";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { MatAutocompleteModule } from "@angular/material/autocomplete";
import { MatButtonModule } from "@angular/material/button";
import { MatCheckboxModule } from "@angular/material/checkbox";
import { MAT_DATE_FORMATS, MatNativeDateModule, MatRippleModule } from "@angular/material/core";
import { MatDatepickerModule } from "@angular/material/datepicker";
import { MatDialogModule } from "@angular/material/dialog";
import { MatDividerModule } from "@angular/material/divider";
import { MatFormFieldModule } from "@angular/material/form-field";
import { MatIconModule } from "@angular/material/icon";
import { MatInputModule } from "@angular/material/input";
import { MatListModule } from "@angular/material/list";
import { MatMenuModule } from "@angular/material/menu";
import { MatPaginatorModule } from "@angular/material/paginator";
import { MatProgressBarModule } from "@angular/material/progress-bar";
import { MatProgressSpinnerModule } from "@angular/material/progress-spinner";
import { MatRadioModule } from "@angular/material/radio";
import { MatSelectModule } from "@angular/material/select";
import { MatSidenavModule } from "@angular/material/sidenav";
import { MatSlideToggleModule } from "@angular/material/slide-toggle";
import { MatSliderModule } from "@angular/material/slider";
import { MatSortModule } from "@angular/material/sort";
import { MatTableModule } from "@angular/material/table";
import { MatTabsModule } from "@angular/material/tabs";
import { MatToolbarModule } from "@angular/material/toolbar";
import { MatTooltipModule } from "@angular/material/tooltip";
import { ExtraOptions, PreloadAllModules, RouterModule } from "@angular/router";
import { TranslocoModule } from "@jsverse/transloco";

export const MY_FORMATS = {
    parse: {
        dateInput: "DD/MM/YYYY",
    },
    display: {
        dateInput: "DD/MM/YYYY",
        monthYearLabel: "MMM YYYY",
        dateA11yLabel: "LL",
        monthYearA11yLabel: "MMMM YYYY",
    },
};

@NgModule({
    providers: [{ provide: MAT_DATE_FORMATS, useValue: MY_FORMATS }, DatePipe],
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        RouterModule,
        TranslocoModule,

        // Material angular module
        MatButtonModule,
        MatFormFieldModule,
        MatIconModule,
        MatInputModule,
        MatProgressSpinnerModule,
        MatDividerModule,
        MatSelectModule,
        MatSortModule,
        MatMenuModule,
        MatListModule,
        MatTooltipModule,
        MatToolbarModule,
        MatDialogModule,
        MatRadioModule,
        MatPaginatorModule,
        MatTableModule,
        MatTabsModule,
        MatCheckboxModule,
        MatDatepickerModule,
        MatNativeDateModule,
        MatSliderModule,
        MatSidenavModule,
        MatSlideToggleModule,
        MatRippleModule,
        MatProgressBarModule,
        MatAutocompleteModule,

        //Devextreme module
        DxFormModule,
        DxDataGridModule,
        DxSelectBoxModule,
        DxButtonModule,
        DxTextAreaModule,
        DxTextBoxModule,
        DxToolbarModule,
        DxNumberBoxModule,
        DxDateBoxModule,
        DxLoadPanelModule,
        DxFileUploaderModule,
        DxScrollViewModule,
        DxTabPanelModule,
        DxTreeListModule,
        DxTreeViewModule,
        DxDropDownBoxModule,
        DxHtmlEditorModule,
        DxDropDownButtonModule,
        DxListModule,
        DxRadioGroupModule,
        DxAccordionModule,
        DxCheckBoxModule,
        DxSliderModule,
        DxTagBoxModule,
        DxPopupModule,
        DxDateRangeBoxModule,
        DxColorBoxModule,
        DxMapModule,
        DxDrawerModule,
        DxSwitchModule,
        DxAutocompleteModule,
        DxCardViewModule,
        DxCardViewComponent,
    ],
    exports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        RouterModule,
        TranslocoModule,

        // Material angular module
        MatButtonModule,
        MatFormFieldModule,
        MatIconModule,
        MatInputModule,
        MatProgressSpinnerModule,
        MatDividerModule,
        MatSelectModule,
        MatSortModule,
        MatMenuModule,
        MatListModule,
        MatTooltipModule,
        MatToolbarModule,
        MatDialogModule,
        MatRadioModule,
        MatPaginatorModule,
        MatTableModule,
        MatTabsModule,
        MatCheckboxModule,
        MatDatepickerModule,
        MatNativeDateModule,
        MatSliderModule,
        MatSidenavModule,
        MatSlideToggleModule,
        MatRippleModule,
        MatProgressBarModule,
        MatAutocompleteModule,

        //Devextreme module
        DxFormModule,
        DxDataGridModule,
        DxSelectBoxModule,
        DxButtonModule,
        DxTextAreaModule,
        DxTextBoxModule,
        DxToolbarModule,
        DxNumberBoxModule,
        DxDateBoxModule,
        DxLoadPanelModule,
        DxFileUploaderModule,
        DxScrollViewModule,
        DxTabPanelModule,
        DxTreeListModule,
        DxTreeViewModule,
        DxDropDownBoxModule,
        DxHtmlEditorModule,
        DxDropDownButtonModule,
        DxListModule,
        DxRadioGroupModule,
        DxAccordionModule,
        DxCheckBoxModule,
        DxSliderModule,
        DxTagBoxModule,
        DxPopupModule,
        DxDateRangeBoxModule,
        DxColorBoxModule,
        DxMapModule,
        DxDrawerModule,
        DxSwitchModule,
        DxAutocompleteModule,
        DxCardViewModule,
        DxCardViewComponent,
    ],
})
export class SharedModule {}
