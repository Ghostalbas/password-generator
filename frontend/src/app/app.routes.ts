import { Routes } from '@angular/router';
import { PasswordGeneratorComponent } from './views/password-generator/password-generator.component';

export const routes: Routes = [
  { path: '', redirectTo: '/password_generator', pathMatch: 'full' },
  { path: 'password_generator', component: PasswordGeneratorComponent },
  // Future routes can be added here
];
