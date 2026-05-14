import { Routes } from "@angular/router";
import { inject } from "@angular/core";
import { AccountService } from "app/core/services/account-management/individual/account.service";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";
import { AccountSystemComponent } from "./account-system.component";
import { AccountListComponent } from "./account-list/account-list.component";

export default [
    {
        path: "",
        component: AccountSystemComponent,
        children: [
            {
                path: "",
                component: AccountListComponent,
                resolve: {
                    accountLogin: () => inject(AccountService).getAccountLogin(),
                    accounts: () => inject(AccountService).getAccounts(),
                    accountGroups: () => inject(AccountGroupService).getAccountGroups(),
                },
            },
        ],
    },
] as Routes;
