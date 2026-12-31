import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Category } from '../../categories/models/category.model';
import { CategoriesService } from '../../categories/services/categories.service';
import { Task, TaskFormData, TaskQuery } from '../models/task.model';
import { TasksService } from '../services/tasks.service';

@Component({
  selector: 'app-tasks-page',
  imports: [FormsModule],
  templateUrl: './tasks-page.component.html',
})
export class TasksPageComponent implements OnInit {
  private readonly tasksService = inject(TasksService);
  private readonly categoriesService = inject(CategoriesService);

  readonly tasks = signal<Task[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly showForm = signal(false);
  readonly editingTaskId = signal<number | null>(null);
  readonly formError = signal('');
  readonly page = signal(1);
  readonly totalPages = signal(1);
  readonly totalItems = signal(0);

  form: TaskFormData = this.emptyForm();
  search = '';
  statusFilter: number | null = null;
  priorityFilter: number | null = null;
  categoryFilter: number | null = null;

  ngOnInit(): void {
    this.loadTasks();
    this.loadCategories();
  }

  loadTasks(): void {
    this.loading.set(true);
    this.error.set(false);

    const query: TaskQuery = {
      page: this.page(),
      pageSize: 10,
    };

    if (this.search.trim()) {
      query.search = this.search.trim();
    }

    if (this.statusFilter !== null) {
      query.status = Number(this.statusFilter);
    }

    if (this.priorityFilter !== null) {
      query.priority = Number(this.priorityFilter);
    }

    if (this.categoryFilter !== null) {
      query.categoryId = Number(this.categoryFilter);
    }

    this.tasksService.getTasks(query).subscribe({
      next: (response) => {
        this.tasks.set(response.items);
        this.totalPages.set(response.totalPages);
        this.totalItems.set(response.totalItems);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  loadCategories(): void {
    this.categoriesService.getCategories().subscribe({
      next: (categories) => this.categories.set(categories),
      error: () => this.categories.set([]),
    });
  }

  applyFilters(): void {
    this.page.set(1);
    this.loadTasks();
  }

  clearFilters(): void {
    this.search = '';
    this.statusFilter = null;
    this.priorityFilter = null;
    this.categoryFilter = null;
    this.applyFilters();
  }

  previousPage(): void {
    if (this.page() > 1) {
      this.page.update((page) => page - 1);
      this.loadTasks();
    }
  }

  nextPage(): void {
    if (this.page() < this.totalPages()) {
      this.page.update((page) => page + 1);
      this.loadTasks();
    }
  }

  openCreateForm(): void {
    this.editingTaskId.set(null);
    this.form = this.emptyForm();
    this.formError.set('');
    this.showForm.set(true);
  }

  openEditForm(task: Task): void {
    this.editingTaskId.set(task.id);
    this.form = {
      title: task.title,
      description: task.description,
      priority: task.priority,
      status: task.status,
      dueDate: task.dueDate,
      categoryId: task.categoryId,
    };
    this.formError.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
  }

  saveTask(): void {
    const title = this.form.title.trim();

    if (title.length < 3 || title.length > 120) {
      this.formError.set('O título precisa ter entre 3 e 120 caracteres.');
      return;
    }

    const data: TaskFormData = {
      title,
      description: this.form.description?.trim() || null,
      priority: Number(this.form.priority),
      status: Number(this.form.status),
      dueDate: this.form.dueDate || null,
      categoryId: this.form.categoryId ? Number(this.form.categoryId) : null,
    };

    const editingId = this.editingTaskId();
    const request =
      editingId === null
        ? this.tasksService.createTask(data)
        : this.tasksService.updateTask(editingId, data);

    request.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadTasks();
      },
      error: () => {
        this.formError.set('Não foi possível salvar. Confira os dados e tente de novo.');
      },
    });
  }

  completeTask(task: Task): void {
    this.tasksService.completeTask(task.id).subscribe({
      next: () => this.loadTasks(),
      error: () => this.error.set(true),
    });
  }

  reopenTask(task: Task): void {
    this.tasksService.reopenTask(task.id).subscribe({
      next: () => this.loadTasks(),
      error: () => this.error.set(true),
    });
  }

  deleteTask(task: Task): void {
    const confirmed = confirm(`Excluir a tarefa "${task.title}"?`);

    if (!confirmed) {
      return;
    }

    this.tasksService.deleteTask(task.id).subscribe({
      next: () => this.loadTasks(),
      error: () => this.error.set(true),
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

  private emptyForm(): TaskFormData {
    return {
      title: '',
      description: null,
      priority: 2,
      status: 1,
      dueDate: null,
      categoryId: null,
    };
  }
}