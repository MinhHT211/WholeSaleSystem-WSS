import { inject } from "@angular/core";
import { Routes } from "@angular/router";
import { SystemSettingService } from "app/core/services/system-management/system-setting/system-setting.service";
import { SystemSettingSystemComponent } from "./system-setting-system.component";
import { SystemSettingListComponent } from "./system-setting-list/system-setting-list.component";

export default [
    {
        path: "",
        component: SystemSettingSystemComponent,
        children: [
            {
                path: "",
                component: SystemSettingListComponent,
                resolve: {
                    settings: () => inject(SystemSettingService).getAllSystemSettings(),
                },
            },
        ],
    },
] as Routes;
