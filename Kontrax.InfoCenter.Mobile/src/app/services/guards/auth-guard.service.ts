import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthService } from '../auth/auth.service';

@Injectable({
    providedIn: 'root'
})
export class AuthGuardService implements CanActivate {

    constructor(private authService: AuthService,
                private router: Router) {
    }

    canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): Observable<boolean> | Promise<boolean> | boolean {
        /*        if (!this.authService.isAuthenticated()) {
                    //this.router.navigate(['/login']); // TODO: Use ionic NavController for navigation
                    return false;
                }

                return true;*/

        //return this.authService.isAuthenticated();
        return new Promise<boolean>((resolve) => {
            this.authService.isAuthenticated().then(authenticated => {
                if (authenticated) {
                    resolve(true);
                } else {
                    this.router.navigate((['/login']));
                    resolve(false);
                }
            });
        });
    }
}
