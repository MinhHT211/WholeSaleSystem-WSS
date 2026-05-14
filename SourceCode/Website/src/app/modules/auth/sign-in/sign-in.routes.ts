import { SystemInfoService } from 'app/core/services/system-management/information/system-info.service';
import { AuthSignInComponent } from 'app/modules/auth/sign-in/sign-in.component';

import { inject } from '@angular/core';
import { Routes } from '@angular/router';

export default [
    {
        path     : '',
        component: AuthSignInComponent,
        resolve  : {
            systemInfo: () => inject(SystemInfoService).get(),
            keycloakSetting: () => inject(SystemInfoService).getKeycloak(),
        },
    },
] as Routes;
