export interface User {
  id: number;
  name: string;
  email: string;
  password?: string;
  createdAt?: Date;
  updatedAt?: Date;

  phone?: string;
  address?: string;
  cityId?: number;
  cityName?: string; //for displaying 
  state?: string;
  country?: string;
  postalCode?: string;
  dateOfBirth?: Date;
  role?: string;
}

// NEW: User with details interface
export interface UserWithDetails {
  userId: number;
  name: string;
  email: string;
  userCreatedAt?: Date;
  userUpdatedAt?: Date;

  detailId?: number;
  phone?: string;
  address?: string;
  cityId?: number;
  cityName?: string;
  state?: string;
  country?: string;
  postalCode?: string;
  dateOfBirth?: Date;
  role: string;
  detailCreatedAt?: Date;
  detailUpdatedAt?: Date;

   id?: number;
}

// NEW: User details interface for form
export interface UserDetailsForm {
  userId: number;
  phone?: string;
  address?: string;
  cityId?: number;
  state?: string;
  country?: string;
  postalCode?: string;
  dateOfBirth?: Date;
  role: string;
}

export interface City {
  id: number;
  name: string;
}

export interface ApiResponse {
  success: boolean;
  message: string;
  id?: number;
}