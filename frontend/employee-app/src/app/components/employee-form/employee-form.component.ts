import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Department } from '../../models/employee.model';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './employee-form.component.html',
  styleUrl: './employee-form.component.css'
})
export class EmployeeFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly employeeService = inject(EmployeeService);

  departments: Department[] = [];
  employeeId: number | null = null;
  isEditMode = false;
  loading = false;
  saving = false;
  errorMessage = '';
  selectedFile: File | null = null;
  previewUrl: string | null = null;
  existingPhotoUrl: string | null = null;

  form = this.fb.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^[0-9+\-\s()]{7,20}$/)]],
    salary: [null as number | null, [Validators.required, Validators.min(0)]],
    departmentId: [null as number | null, [Validators.required]],
    isActive: [true],
    dateOfJoining: [this.todayIsoDate(), Validators.required],
    address: ['', Validators.maxLength(500)]
  });

  ngOnInit(): void {
    this.employeeService.getDepartments().subscribe({
      next: (data) => (this.departments = data),
      error: () => (this.errorMessage = 'Unable to load departments.')
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam && idParam !== 'new') {
      this.employeeId = Number(idParam);
      this.isEditMode = true;
      this.loadEmployee(this.employeeId);
    }
  }

  loadEmployee(id: number): void {
    this.loading = true;
    this.employeeService.getEmployee(id).subscribe({
      next: (emp) => {
        this.form.patchValue({
          firstName: emp.firstName,
          lastName: emp.lastName,
          email: emp.email,
          phoneNumber: emp.phoneNumber,
          salary: emp.salary,
          departmentId: emp.departmentId,
          isActive: emp.isActive,
          dateOfJoining: emp.dateOfJoining?.substring(0, 10),
          address: emp.address || ''
        });
        this.existingPhotoUrl = this.employeeService.photoUrl(
          emp.profilePhotoUrl || emp.profilePhotoPath
        );
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.errorMessage = 'Employee not found.';
      }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const allowed = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];
    if (!allowed.includes(file.type)) {
      this.errorMessage = 'Please upload a JPG, PNG, GIF, or WEBP image.';
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.errorMessage = 'Profile photo must be 5 MB or smaller.';
      input.value = '';
      return;
    }

    this.errorMessage = '';
    this.selectedFile = file;

    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
    }
    this.previewUrl = URL.createObjectURL(file);
  }

  clearPhotoSelection(): void {
    this.selectedFile = null;
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
      this.previewUrl = null;
    }
  }

  get photoPreview(): string | null {
    return this.previewUrl || this.existingPhotoUrl;
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage = 'Please fill in all required fields correctly.';
      return;
    }

    const value = this.form.getRawValue();
    const formData = new FormData();
    formData.append('FirstName', value.firstName!.trim());
    formData.append('LastName', value.lastName!.trim());
    formData.append('Email', value.email!.trim());
    formData.append('PhoneNumber', value.phoneNumber!.trim());
    formData.append('Salary', String(value.salary ?? 0));
    formData.append('DepartmentId', String(value.departmentId));
    formData.append('IsActive', String(value.isActive ?? true));
    formData.append('DateOfJoining', value.dateOfJoining || this.todayIsoDate());
    formData.append('Address', value.address?.trim() || '');

    if (this.selectedFile) {
      formData.append('ProfilePhoto', this.selectedFile, this.selectedFile.name);
    }

    this.saving = true;
    this.errorMessage = '';

    const request$ =
      this.isEditMode && this.employeeId
        ? this.employeeService.updateEmployee(this.employeeId, formData)
        : this.employeeService.createEmployee(formData);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.router.navigate(['/employees']);
      },
      error: (err) => {
        this.saving = false;
        this.errorMessage =
          err?.error?.message ||
          err?.error?.title ||
          'Failed to save employee. Check the API and try again.';
      }
    });
  }

  private todayIsoDate(): string {
    return new Date().toISOString().substring(0, 10);
  }

  hasError(controlName: string, error: string): boolean {
    const control = this.form.get(controlName);
    return !!(control && control.touched && control.hasError(error));
  }
}
