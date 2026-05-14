import { Routes } from "@angular/router";
import { inject } from "@angular/core";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { UpdateProfileComponent } from "./update-profile.component";

export default [
    {
        path: "",
        component: UpdateProfileComponent,
        resolve: {
            accountLogin: () => inject(AccountService).getAccountLogin(),
        },
    },
] as Routes;
