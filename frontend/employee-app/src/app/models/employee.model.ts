export interface Employee {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  salary: number;
  profilePhotoPath?: string | null;
  profilePhotoUrl?: string | null;
  departmentId: number;
  departmentName?: string | null;
  isActive: boolean;
  dateOfJoining: string;
  address?: string | null;
  createdAt: string;
  updatedAt?: string | null;
}

export interface Department {
  id: number;
  name: string;
  description?: string | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface EmployeeFormModel {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  salary: number | null;
  departmentId: number | null;
  isActive: boolean;
  dateOfJoining: string;
  address: string;
  profilePhoto?: File | null;
}
