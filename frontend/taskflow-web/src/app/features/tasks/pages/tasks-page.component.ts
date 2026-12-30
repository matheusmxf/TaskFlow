import { Component, inject, OnInit, signal } from '@angular/core';

import { Task } from '../models/task.model';
import { TasksService } from '../services/tasks.service';

@Component({
  selector: 'app-tasks-page',
  templateUrl: './tasks-page.component.html',
})
export class TasksPageComponent implements OnInit {
  private readonly tasksService = inject(TasksService);

  readonly tasks = signal<Task[]>([]);
  readonly loading = signal(true);
  readonly error = signal(false);

  ngOnInit(): void {
    this.tasksService.getTasks().subscribe({
      next: (response) => {
        this.tasks.set(response.items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  statusLabel(status: number): string {
    switch (status) {
      case 2:
        return 'Em andamento';
      case 3:
        return 'Concluída';
      default:
        return 'Pendente';
    }
  }

  priorityLabel(priority: number): string {
    switch (priority) {
      case 1:
        return 'Baixa';
      case 3:
        return 'Alta';
      default:
        return 'Média';
    }
  }

  formatDate(dueDate: string | null): string {
    if (!dueDate) {
      return 'Sem prazo';
    }

    const [year, month, day] = dueDate.split('-');
    return `${day}/${month}/${year}`;
  }
}