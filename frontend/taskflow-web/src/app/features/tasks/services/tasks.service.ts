import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import {
  PagedResponse,
  Task,
  TaskFormData,
  TaskQuery,
} from '../models/task.model';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5291/api/tasks';

  getTasks(query: TaskQuery): Observable<PagedResponse<Task>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize);

    if (query.search) {
      params = params.set('search', query.search);
    }

    if (query.status !== undefined) {
      params = params.set('status', query.status);
    }

    if (query.priority !== undefined) {
      params = params.set('priority', query.priority);
    }

    if (query.categoryId !== undefined) {
      params = params.set('categoryId', query.categoryId);
    }

    return this.http.get<PagedResponse<Task>>(this.apiUrl, { params });
  }

  createTask(data: TaskFormData): Observable<Task> {
    return this.http.post<Task>(this.apiUrl, data);
  }

  updateTask(id: number, data: TaskFormData): Observable<Task> {
    return this.http.put<Task>(`${this.apiUrl}/${id}`, data);
  }

  completeTask(id: number): Observable<Task> {
    return this.http.patch<Task>(`${this.apiUrl}/${id}/complete`, {});
  }

  reopenTask(id: number): Observable<Task> {
    return this.http.patch<Task>(`${this.apiUrl}/${id}/reopen`, {});
  }

  deleteTask(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}