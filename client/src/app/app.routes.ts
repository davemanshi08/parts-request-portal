import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./features/request-list/request-list.component').then(m => m.RequestListComponent) },
  { path: 'new', loadComponent: () => import('./features/request-form/request-form.component').then(m => m.RequestFormComponent) },
  { path: '**', redirectTo: '' },
];
