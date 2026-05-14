import { initialDataResolver } from "app/app.resolvers";
import { AuthGuard } from "app/core/auth/guards/auth.guard";
import { NoAuthGuard } from "app/core/auth/guards/noAuth.guard";
import { LayoutComponent } from "app/layout/layout.component";

import { Route } from "@angular/router";

// @formatter:off
/* eslint-disable max-len */
/* eslint-disable @typescript-eslint/explicit-function-return-type */
export const appRoutes: Route[] = [
    // Redirect empty path to '/management/account-group'
    { path: "", pathMatch: "full", redirectTo: "management/account-group" },

    // Redirect signed-in user to '/management/account-group'
    { path: "signed-in-redirect", pathMatch: "full", redirectTo: "management/account-group" },

    // Auth routes for guests
    {
        path: "",
        canActivate: [NoAuthGuard],
        canActivateChild: [NoAuthGuard],
        component: LayoutComponent,
        data: {
            layout: "empty",
        },
        children: [
            { path: "sign-in", loadChildren: () => import("app/modules/auth/sign-in/sign-in.routes") },
            { path: "password-reset", loadChildren: () => import("app/modules/auth/password-reset/password-reset.routes") },
        ],
    },

    // Auth routes for authenticated users
    {
        path: "",
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        component: LayoutComponent,
        data: {
            layout: "empty",
        },
        children: [
            { path: "sign-out", loadChildren: () => import("app/modules/auth/sign-out/sign-out.routes") },
        ],
    },

    // Admin routes
    {
        path: "",
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        component: LayoutComponent,
        resolve: {
            initialData: initialDataResolver,
        },
        children: [
            { path: "welcome", loadComponent: () => import("app/modules/welcome/welcome.component").then((m) => m.WelcomeComponent) },
            // Management
            { path: "management", children: [
                { path: "account-group", loadChildren: () => import("app/modules/management/account-group/account-group-system.routes") },
                { path: "account", loadChildren: () => import("app/modules/management/account/account-system.routes") },
            ]},
        ],
    },
    { path: "**", redirectTo: "management/account-group" },
];
