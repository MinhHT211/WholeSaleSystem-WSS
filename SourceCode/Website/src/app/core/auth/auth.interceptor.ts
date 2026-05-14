import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpRequest } from "@angular/common/http";
import { inject } from "@angular/core";
import { AuthService } from "app/core/auth/auth.service";
import { AuthUtils } from "app/core/auth/auth.utils";
import { catchError, Observable, throwError } from "rxjs";
import { AppStorageService } from "../app-storage/app.storage";

/**
 * Intercept
 *
 * @param req
 * @param next
 */
export const authInterceptor = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
    const authService = inject(AuthService);
    const storageService = inject(AppStorageService);

    // Bỏ qua các request đến Keycloak để tránh CORS preflight do custom headers
    const keycloakAuthority = storageService.keycloakSetting?.ServerUrl;
    const isKeycloakRequest = keycloakAuthority && req.url.startsWith(keycloakAuthority);
    if (isKeycloakRequest) {
        return next(req);
    }

    let newReq = req;

    // Request
    //
    // If the access token didn't expire, add the Authorization header.
    // We won't add the Authorization header if the access token expired.
    // This will force the server to return a "401 Unauthorized" response
    // for the protected API routes which our response interceptor will
    // catch and delete the access token from the local storage while logging
    // the user out from the app.
    if (storageService.accessToken && !AuthUtils.isTokenExpired(storageService.accessToken)) {
        newReq = newReq.clone({
            headers: newReq.headers.set("Authorization", "Bearer " + storageService.accessToken),
        });
    }

    // Response
    return next(newReq).pipe(
        catchError((error) => {
            // Catch "401 Unauthorized" responses
            if (error instanceof HttpErrorResponse && error.status === 401) {
                // Sign out
                authService.signOut();

                // Reload the app
                location.reload();
            }

            return throwError(error);
        }),
    );
};
