import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Category } from '../models/category.model';
import { CategoriesService } from '../services/categories.service';

@Component({
  selector: 'app-categories-page',
  imports: [FormsModule],
  templateUrl: './categories-page.component.html',
})
export class CategoriesPageComponent implements OnInit {
  private readonly categoriesService = inject(CategoriesService);

  readonly categories = signal<Category[]>([]);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly showForm = signal(false);
  readonly editingCategoryId = signal<number | null>(null);
  readonly formError = signal('');
  readonly deleteError = signal('');

  name = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading.set(true);
    this.error.set(false);

    this.categoriesService.getCategories().subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  openCreateForm(): void {
    this.editingCategoryId.set(null);
    this.name = '';
    this.formError.set('');
    this.showForm.set(true);
  }

  openEditForm(category: Category): void {
    this.editingCategoryId.set(category.id);
    this.name = category.name;
    this.formError.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
  }

  saveCategory(): void {
    const name = this.name.trim();

    if (name.length === 0 || name.length > 60) {
      this.formError.set('O nome é obrigatório e precisa ter até 60 caracteres.');
      return;
    }

    const editingId = this.editingCategoryId();
    const request =
      editingId === null
        ? this.categoriesService.createCategory(name)
        : this.categoriesService.updateCategory(editingId, name);

    request.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadCategories();
      },
      error: () => {
        this.formError.set('Não foi possível salvar. Confira o nome e tente de novo.');
      },
    });
  }

  deleteCategory(category: Category): void {
    const confirmed = confirm(`Excluir a categoria "${category.name}"?`);

    if (!confirmed) {
      return;
    }

    this.deleteError.set('');

    this.categoriesService.deleteCategory(category.id).subscribe({
      next: () => this.loadCategories(),
      error: (response) => {
        if (response.status === 409) {
          this.deleteError.set(
            'Não é possível excluir uma categoria que possui tarefas.',
          );
        } else {
          this.deleteError.set('Não foi possível excluir a categoria.');
        }
      },
    });
  }
}