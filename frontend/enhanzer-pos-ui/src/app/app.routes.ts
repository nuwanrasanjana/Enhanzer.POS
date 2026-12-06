import { Routes } from '@angular/router';
import { LoginPageComponent } from './features/auth/pages/login-page/login-page.component';
import { PurchaseBillPageComponent } from './features/bill/pages/purchase-bill-page/purchase-bill-page.component';
import { authGuard } from './features/auth/guards/auth.guard';

export const routes: Routes = [
    {
        path: "",
        redirectTo: 'login',
        pathMatch: 'full'
    },
    {
        path: "login",
        loadComponent: () =>
            import('./features/auth/pages/login-page/login-page.component')
                .then(m => m.LoginPageComponent)

    },
    {
        path: "purchase-bill",
        canActivate: [authGuard],
        loadComponent: () =>
            import('./features/bill/pages/purchase-bill-page/purchase-bill-page.component')
                .then(m => m.PurchaseBillPageComponent)
    },
    {
        path: "**",
        redirectTo: 'login'
    }
];
