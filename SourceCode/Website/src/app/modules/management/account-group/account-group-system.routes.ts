import { Routes } from "@angular/router";
import { AccountGroupSystemComponent } from "./account-group-system.component";
import { AccountGroupListComponent } from "./account-group-list/account-group-list.component";
import { inject } from "@angular/core";
import { AccountGroupService } from "app/core/services/account-management/individual/account-group.service";

export default [
    {
        path: "",
        component: AccountGroupSystemComponent,
        children: [
            {
                path: "",
                component: AccountGroupListComponent,
                resolve: {
                    accountGroups: () => inject(AccountGroupService).getAccountGroups(),
                },
            },
        ],
    },
] as Routes;
