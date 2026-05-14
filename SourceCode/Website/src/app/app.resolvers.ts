import { NavigationService } from "app/core/services/navigation/navigation.service";

import { inject } from "@angular/core";

export const initialDataResolver = () => {
    const navigationService = inject(NavigationService);

    // Fork join multiple API endpoint calls to wait all of them to finish
    return navigationService.get();
};
