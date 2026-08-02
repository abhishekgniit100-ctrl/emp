import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Department, Employee } from '../../models/employee.model';
import { EmployeeService } from '../../services/employee.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.css'
})
export class EmployeeListComponent implements OnInit {
  private readonly employeeService = inject(EmployeeService);
  private readonly auth = inject(AuthService);

  employees: Employee[] = [];
  departments: Department[] = [];

  pageNumber = 1;
  pageSize = 5;
  totalCount = 0;
  totalPages = 0;

  search = '';
  departmentId: number | null = null;
  isActiveFilter: string = '';

  loading = false;
  errorMessage = '';
  successMessage = '';

  get isAdmin(): boolean {
    return this.auth.isAdmin();
  }

  ngOnInit(): void {
    this.loadDepartments();
    this.loadEmployees();
  }

  loadDepartments(): void {
    this.employeeService.getDepartments().subscribe({
      next: (data) => (this.departments = data),
      error: () => (this.errorMessage = 'Unable to load departments. Is the API running?')
    });
  }

  loadEmployees(): void {
    this.loading = true;
    this.errorMessage = '';

    let isActive: boolean | null = null;
    if (this.isActiveFilter === 'true') isActive = true;
    if (this.isActiveFilter === 'false') isActive = false;

    this.employeeService
      .getEmployees({
        pageNumber: this.pageNumber,
        pageSize: this.pageSize,
        search: this.search,
        departmentId: this.departmentId,
        isActive
      })
      .subscribe({
        next: (result) => {
          this.employees = result.items;
          this.totalCount = result.totalCount;
          this.totalPages = result.totalPages;
          this.pageNumber = result.pageNumber;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
          this.errorMessage = 'Unable to load employees. Start the .NET API on http://localhost:5135.';
        }
      });
  }

  onSearch(): void {
    this.pageNumber = 1;
    this.loadEmployees();
  }

  clearFilters(): void {
    this.search = '';
    this.departmentId = null;
    this.isActiveFilter = '';
    this.pageNumber = 1;
    this.loadEmployees();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages || page === this.pageNumber) return;
    this.pageNumber = page;
    this.loadEmployees();
  }

  deleteEmployee(employee: Employee): void {
    if (!this.auth.isAdmin()) {
      this.errorMessage = 'Only admin can delete employees. Please login.';
      return;
    }

    const name = `${employee.firstName} ${employee.lastName}`;
    if (!confirm(`Delete employee "${name}"? This cannot be undone.`)) return;

    this.employeeService.deleteEmployee(employee.id).subscribe({
      next: () => {
        this.successMessage = `Employee "${name}" deleted.`;
        if (this.employees.length === 1 && this.pageNumber > 1) {
          this.pageNumber -= 1;
        }
        this.loadEmployees();
        setTimeout(() => (this.successMessage = ''), 3000);
      },
      error: (err) => {
        this.errorMessage =
          err?.status === 401
            ? 'Session expired. Please login as admin again.'
            : 'Failed to delete employee.';
      }
    });
  }

  photoUrl(employee: Employee): string | null {
    return this.employeeService.photoUrl(employee.profilePhotoUrl || employee.profilePhotoPath);
  }

  get pages(): number[] {
    const maxButtons = 5;
    if (this.totalPages <= maxButtons) {
      return Array.from({ length: this.totalPages }, (_, i) => i + 1);
    }

    let start = Math.max(1, this.pageNumber - 2);
    let end = Math.min(this.totalPages, start + maxButtons - 1);
    start = Math.max(1, end - maxButtons + 1);
    return Array.from({ length: end - start + 1 }, (_, i) => start + i);
  }
}
