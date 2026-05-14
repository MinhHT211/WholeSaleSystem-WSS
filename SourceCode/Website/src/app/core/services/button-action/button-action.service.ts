import { Injectable } from "@angular/core";
import { TranslocoService } from "@jsverse/transloco";
import { eActionButton } from "app/core/enums/action-button.enum";

@Injectable({
    providedIn: "root",
})
export class ButtonActionService {
    constructor(private transloco: TranslocoService) {}

    private ActionButtonPropertiesMapping: Map<eActionButton, any> = new Map([
        [eActionButton.EDIT, { id: eActionButton.EDIT, icon: "edit", textKey: "action-edit" }],
        [eActionButton.DELETE, { id: eActionButton.DELETE, icon: "trash", textKey: "action-delete" }],
        [eActionButton.RESTORE, { id: eActionButton.RESTORE, icon: "revert", textKey: "action-restore" }],
        [eActionButton.ACTIVE, { id: eActionButton.ACTIVE, icon: "check", textKey: "action-active" }],
        [eActionButton.INACTIVE, { id: eActionButton.INACTIVE, icon: "close", textKey: "action-inactive" }],
    ]);

    public createActionButtons(actions: eActionButton[]): any[] {
        return actions
            .map((action) => {
                const properties = this.ActionButtonPropertiesMapping.get(action);
                if (properties) {
                    // Create a copy and add the translated text
                    return {
                        ...properties,
                        text: this.transloco.translate(properties.textKey),
                    };
                }
                return properties;
            })
            .filter((button) => button != null);
    }

    public createActionButtonsWithSubmenus(actions: eActionButton[]): any[] {
        return actions
            .map((action) => {
                const properties = this.ActionButtonPropertiesMapping.get(action);
                if (properties && properties.submenuItems) {
                    // For buttons with submenus, return the expanded submenu items
                    return properties.submenuItems
                        .map((submenuAction: eActionButton) => {
                            const submenuProperties = this.ActionButtonPropertiesMapping.get(submenuAction);
                            if (submenuProperties) {
                                return {
                                    ...submenuProperties,
                                    text: this.transloco.translate(submenuProperties.textKey),
                                };
                            }
                            return submenuProperties;
                        })
                        .filter((item) => item !== undefined);
                }
                if (properties) {
                    return {
                        ...properties,
                        text: this.transloco.translate(properties.textKey),
                    };
                }
                return properties;
            })
            .filter((button) => button != null)
            .flat();
    }
}
