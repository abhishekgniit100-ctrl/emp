import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Department, Employee, PagedResult } from '../models/employee.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private readonly baseUrl = `${environment.apiUrl}/employees`;
  private readonly departmentsUrl = `${environment.apiUrl}/departments`;

  constructor(private http: HttpClient) {}

  getEmployees(options: {
    pageNumber?: number;
    pageSize?: number;
    search?: string;
    departmentId?: number | null;
    isActive?: boolean | null;
  } = {}): Observable<PagedResult<Employee>> {
    let params = new HttpParams()
      .set('pageNumber', String(options.pageNumber ?? 1))
      .set('pageSize', String(options.pageSize ?? 10));

    if (options.search?.trim()) {
      params = params.set('search', options.search.trim());
    }
    if (options.departmentId != null) {
      params = params.set('departmentId', String(options.departmentId));
    }
    if (options.isActive != null) {
      params = params.set('isActive', String(options.isActive));
    }

    return this.http.get<PagedResult<Employee>>(this.baseUrl, { params });
  }

  getEmployee(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.baseUrl}/${id}`);
  }

  createEmployee(formData: FormData): Observable<Employee> {
    return this.http.post<Employee>(this.baseUrl, formData);
  }

  updateEmployee(id: number, formData: FormData): Observable<Employee> {
    return this.http.put<Employee>(`${this.baseUrl}/${id}`, formData);
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(this.departmentsUrl);
  }

  photoUrl(pathOrUrl?: string | null): string | null {
    if (!pathOrUrl) return null;
    if (pathOrUrl.startsWith('http')) return pathOrUrl;
    return `${environment.apiBaseUrl}${pathOrUrl.startsWith('/') ? '' : '/'}${pathOrUrl}`;
  }
}
