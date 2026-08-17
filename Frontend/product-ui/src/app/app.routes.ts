import { Routes } from '@angular/router';

import {
  authGuard
} from './guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./components/login/login')
        .then(module => module.Login)
  },
  {
    path: 'products/add',
    canActivate: [authGuard],
    loadComponent: () =>
      import(
        './components/product-form/product-form'
      ).then(
        module => module.ProductForm
      )
  },
  {
    path: 'products/:id/edit',
    canActivate: [authGuard],
    loadComponent: () =>
      import(
        './components/product-form/product-form'
      ).then(
        module => module.ProductForm
      )
  },
  {
    path: 'products/:id',
    canActivate: [authGuard],
    loadComponent: () =>
      import(
        './components/product-detail/product-detail'
      ).then(
        module => module.ProductDetail
      )
  },
  {
    path: 'products',
    canActivate: [authGuard],
    loadComponent: () =>
      import(
        './components/product-list/product-list'
      ).then(
        module => module.ProductList
      )
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'products'
  },
  {
    path: '**',
    redirectTo: 'products'
  }
];