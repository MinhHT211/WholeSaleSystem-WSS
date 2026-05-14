import { SystemInfoService } from "app/core/services/system-management/information/system-info.service";
import { PasswordResetComponent } from "./password-reset.component";

import { inject } from "@angular/core";
import { Routes } from "@angular/router";

export default [
    {
        path: "",
        component: PasswordResetComponent,
        resolve: {
            systemInfo: () => inject(SystemInfoService).get(),
        },
    },
] as Routes;
