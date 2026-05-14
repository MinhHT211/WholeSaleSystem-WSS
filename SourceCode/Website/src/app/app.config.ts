import { provideHttpClient } from "@angular/common/http";
import { ApplicationConfig, importProvidersFrom, inject, isDevMode, provideAppInitializer } from "@angular/core";
import { LuxonDateAdapter } from "@angular/material-luxon-adapter";
import { DateAdapter, MAT_DATE_FORMATS } from "@angular/material/core";
import { provideAnimations } from "@angular/platform-browser/animations";
import { provideRouter, withHashLocation, withInMemoryScrolling } from "@angular/router";
import { provideFuse } from "@fuse";
import { TranslocoService, provideTransloco } from "@jsverse/transloco";
import { appRoutes } from "app/app.routes";
import { provideAuth } from "app/core/auth/auth.provider";
import { provideIcons } from "app/core/icons/icons.provider";
import { LoggerModule, NgxLoggerLevel } from "ngx-logger";
import { forkJoin, map, switchMap, tap } from "rxjs";
import { AuthService } from "./core/auth/auth.service";
import { AppStorageService } from "./core/app-storage/app.storage";
import { ConfigService } from "./core/configs/config.service";
import { TranslocoHttpLoader } from "./core/transloco/transloco.http-loader";
import { LoggerService } from "./core/services/logger/logger.service";
import { SystemInfoService } from "./core/services/system-management/information/system-info.service";

export const appConfig: ApplicationConfig = {
    providers: [
        provideAnimations(),
        provideRouter(appRoutes, withHashLocation(), withInMemoryScrolling({ scrollPositionRestoration: "enabled" })),

        // Material Date Adapter
        {
            provide: DateAdapter,
            useClass: LuxonDateAdapter,
        },
        {
            provide: MAT_DATE_FORMATS,
            useValue: {
                parse: {
                    dateInput: "D",
                },
                display: {
                    dateInput: "DDD",
                    monthYearLabel: "LLL yyyy",
                    dateA11yLabel: "DD",
                    monthYearA11yLabel: "LLLL yyyy",
                },
            },
        },

        // Transloco Config
        provideTransloco({
            config: {
                availableLangs: [
                    {
                        id: "vi",
                        label: "Vietnamese",
                    },
                ],
                defaultLang: "vi",
                fallbackLang: "vi",
                reRenderOnLangChange: true,
                prodMode: !isDevMode(),
            },
            loader: TranslocoHttpLoader,
        }),
        provideAppInitializer(() => {
            // Config
            const configService = inject(ConfigService);
            // Tải cấu hình API
            const loadConfig$ = configService.loadConfigs();

            // Transloco
            const translocoService = inject(TranslocoService);
            const appStorageService = inject(AppStorageService);
            const availableLangs = translocoService.getAvailableLangs();
            const availableLangIds = Array.isArray(availableLangs) ? availableLangs.map((lang: any) => (typeof lang === "string" ? lang : lang?.id)).filter((langId): langId is string => !!langId) : [];
            const defaultLang = translocoService.getDefaultLang();
            const preferredLang = appStorageService.uiLanguage;
            const startupLang = availableLangIds.includes(preferredLang) ? preferredLang : availableLangIds.includes(defaultLang) ? defaultLang : (availableLangIds[0] ?? defaultLang);

            translocoService.setActiveLang(startupLang);
            appStorageService.uiLanguage = startupLang;
            // Tải ngôn ngữ mặc định
            const loadLang$ = translocoService.load(startupLang);

            // SystemInfoService — inject sau khi cần
            const systemInfoService = inject(SystemInfoService);

            // Đảm bảo cả hai quá trình đều hoàn thành, sau đó gọi Keycloak setting
            return forkJoin([loadLang$, loadConfig$]).pipe(
                switchMap(() => systemInfoService.getKeycloak()),
                map(() => undefined),
            );
        }),

        // Fuse
        provideAuth(),
        provideIcons(),
        provideFuse({
            fuse: {
                layout: "dense",
                scheme: "light",
                screens: {
                    sm: "600px",
                    md: "960px",
                    lg: "1280px",
                    xl: "1440px",
                },
                theme: "theme-cyan",
                themes: [
                    {
                        id: "theme-default",
                        name: "Default",
                    },
                    {
                        id: "theme-brand",
                        name: "Brand",
                    },
                    {
                        id: "theme-teal",
                        name: "Teal",
                    },
                    {
                        id: "theme-rose",
                        name: "Rose",
                    },
                    {
                        id: "theme-purple",
                        name: "Purple",
                    },
                    {
                        id: "theme-cyan",
                        name: "Cyan",
                    },
                ],
            },
        }),

        // Logger
        importProvidersFrom(
            LoggerModule.forRoot({
                // Default level, will be overridden after loading config
                level: NgxLoggerLevel.DEBUG, // Mức độ log trong ứng dụng
                serverLogLevel: NgxLoggerLevel.ERROR, // Mức độ log gửi lên server
                disableConsoleLogging: false, // Nếu muốn log ra console
                enableSourceMaps: true, // Bật tính năng source maps
                proxiedSteps: 1, // Bỏ qua 1 bước trong stack trace để lấy đúng vị trí gọi
            }),
        ),
        LoggerService,
    ],
};
