import { Component } from "@angular/core";

@Component({
    selector: "app-welcome",
    standalone: true,
    template: `
        <div class="welcome-page">
            <h1>WELCOME</h1>
        </div>
    `,
    styles: [
        `
            .welcome-page {
                min-height: 100vh;
                display: flex;
                align-items: center;
                justify-content: center;
                background: #f8fafc;
            }

            h1 {
                margin: 0;
                font-size: 4rem;
                font-weight: 800;
                letter-spacing: 0.2rem;
                color: #0f172a;
            }
        `,
    ],
})
export class WelcomeComponent {}
