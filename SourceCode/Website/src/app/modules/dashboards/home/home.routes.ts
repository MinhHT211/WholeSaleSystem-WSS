import { Routes } from "@angular/router";
import { HomeListComponent } from "./home-list/home-list.component";
import { HomeComponent } from "./home.component";

export default [
    {
        path: "",
        component: HomeComponent,
        children: [
            {
                path: "",
                component: HomeListComponent,
            },
        ],
    },
] as Routes;
