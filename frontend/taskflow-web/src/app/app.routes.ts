import { Routes } from '@angular/router';

import { CategoriesPageComponent } from './features/categories/pages/categories-page.component';
import { DashboardPageComponent } from './features/dashboard/pages/dashboard-page.component';
import { TasksPageComponent } from './features/tasks/pages/tasks-page.component';

export const routes: Routes = [
  { path: '', component: DashboardPageComponent, title: 'TaskFlow - Dashboard' },
  { path: 'tarefas', component: TasksPageComponent, title: 'TaskFlow - Tarefas' },
  { path: 'categorias', component: CategoriesPageComponent, title: 'TaskFlow - Categorias' },
];