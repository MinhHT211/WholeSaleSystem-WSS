import { Routes } from "@angular/router";
import { inject } from "@angular/core";
import { OrganizationComponent } from "./organization.component";
import { OrganizationListComponent } from "./organization-list/organization-list.component";
import { OrganizationService } from "app/core/services/organization-management/organization.service";

export default [
    {
        path: "",
        component: OrganizationComponent,
        children: [
            {
                path: "",
                component: OrganizationListComponent,
                resolve: {
                    organizations: () => inject(OrganizationService).getOrganizations(),
                },
            },
        ],
    },
] as Routes;
