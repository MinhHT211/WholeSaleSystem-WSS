import { provideHttpClient, withInterceptors } from "@angular/common/http";
import { EnvironmentProviders, Provider, inject, provideEnvironmentInitializer } from "@angular/core";
import { AuthService } from "app/core/auth/auth.service";
import { authInterceptor } from "./auth.interceptor";

// Register the Initializer
export const provideAuth = (): Array<Provider | EnvironmentProviders> => {
    return [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideEnvironmentInitializer(() => inject(AuthService)),
    ];
};
