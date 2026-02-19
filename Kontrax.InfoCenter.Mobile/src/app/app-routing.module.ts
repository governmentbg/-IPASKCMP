import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { AuthGuardService } from './services/guards/auth-guard.service';

const routes: Routes = [
    {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
    },
    {
        path: 'home',
        loadChildren: () => import('./home/home.module').then(m => m.HomePageModule),
        canActivate: [AuthGuardService]
    },
    {
        path: 'home/:sendSuccess',
        loadChildren: () => import('./home/home.module').then(m => m.HomePageModule),
        canActivate: [AuthGuardService]
    },
    {path: 'login', loadChildren: () => import('./login/login.module').then(m => m.LoginPageModule)},
    {path: 'register', loadChildren: () => import('./register/register.module').then(m => m.RegisterPageModule)},
    {path: 'settings/account', loadChildren: () => import('./settings/account/account.module').then(m => m.AccountPageModule), canActivate: [AuthGuardService]},
    {
        path: 'settings/change-password',
        loadChildren: () => import('./settings/change-password/change-password.module').then(m => m.ChangePasswordPageModule),
        canActivate: [AuthGuardService]
    },
    {path: 'signal/script', loadChildren: () => import('./signal/script/script.module').then(m => m.ScriptPageModule), canActivate: [AuthGuardService]},
    {path: 'signal/category', loadChildren: () => import('./signal/category/category.module').then(m => m.CategoryPageModule), canActivate: [AuthGuardService]},
    {path: 'signal/location', loadChildren: () => import('./signal/location/location.module').then(m => m.LocationPageModule), canActivate: [AuthGuardService]},
    {
        path: 'signal/confirm-address',
        loadChildren: () => import('./signal/confirm-address/confirm-address.module').then(m => m.ConfirmAddressPageModule),
        canActivate: [AuthGuardService]
    },
    {
        path: 'signal/description',
        loadChildren: () => import('./signal/description/description.module').then(m => m.DescriptionPageModule),
        canActivate: [AuthGuardService]
    },
    {
        path: 'signal/attached-documents',
        loadChildren: () => import('./signal/attached-documents/attached-documents.module').then(m => m.AttachedDocumentsPageModule),
        canActivate: [AuthGuardService]
    },
    { path: 'signal/send', loadChildren: () => import('./signal/send/send.module').then(m => m.SendPageModule), canActivate: [AuthGuardService] },
    { path: 'signal/details/:id/:hasMap', loadChildren: () => import('./signal/details/details.module').then(m => m.DetailsPageModule), canActivate: [AuthGuardService] },
    { path: 'signal/details/:id', loadChildren: () => import('./signal/details/details.module').then(m => m.DetailsPageModule), canActivate: [AuthGuardService] },
    {path: 'signal/survey', loadChildren: () => import('./signal/survey/survey.module').then(m => m.SurveyPageModule), canActivate: [AuthGuardService]},
    {path: 'signal/nearest-signals', loadChildren: () => import('./signal/nearest-signals/nearest-signals.module').then(m => m.NearestSignalsPageModule), canActivate: [AuthGuardService]},
  {
    path: 'about',
    loadChildren: () => import('./about/about.module').then( m => m.AboutPageModule)
  },
  {
    path: 'signal/map',
    loadChildren: () => import('./signal/map/map.module').then( m => m.MapPageModule)
  },
  {
    path: 'message/list',
    loadChildren: () => import('./message/list/list.module').then( m => m.ListPageModule)
  },
  {
    path: 'message/details/:id',
    loadChildren: () => import('./message/details/details.module').then( m => m.DetailsPageModule)
  },
  {
    path: 'signal/feedback/:id',
    loadChildren: () => import('./signal/feedback/feedback.module').then( m => m.FeedbackPageModule)
  },
];

@NgModule({
    imports: [RouterModule.forRoot(routes)],
    exports: [RouterModule]
})
export class AppRoutingModule {
}
