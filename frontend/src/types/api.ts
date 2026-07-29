export type Role = "Admin" | "Customer";

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface UserProfile {
  id: string;
  email: string;
  fullName: string;
  roles: Role[];
}

export interface LoginResult {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  user: UserProfile;
}

export interface RefreshResult {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
}

export interface Category {
  id: string;
  name: string;
  description: string | null;
  productCount: number;
}

export interface Product {
  id: string;
  sku: string;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  imageUrl: string | null;
  isActive: boolean;
  categoryId: string;
  categoryName: string;
}

export interface CartItem {
  id: string;
  productId: string;
  productName: string;
  productImageUrl: string | null;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
  availableStock: number;
}

export interface Cart {
  id: string;
  items: CartItem[];
  subtotal: number;
}

export type OrderStatus = "Pending" | "PaymentProcessing" | "Paid" | "PaymentFailed" | "Shipped" | "Delivered" | "Cancelled";

export interface OrderItem {
  id: string;
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface Order {
  id: string;
  orderNumber: string;
  status: OrderStatus;
  shippingFullName: string;
  shippingPhone: string;
  shippingAddressLine1: string;
  shippingAddressLine2: string | null;
  shippingCity: string;
  total: number;
  items: OrderItem[];
  createdAtUtc: string;
}

export type PaymentStatus = "Pending" | "Succeeded" | "Failed" | "Refunded";

export interface Payment {
  id: string;
  orderId: string;
  amount: number;
  status: PaymentStatus;
  provider: string;
  idempotencyKey: string;
  providerReference: string | null;
  failureReason: string | null;
}

export type AuditAction = "Create" | "Update" | "Delete" | "Login" | "LoginFailed" | "Logout" | "TokenRefresh";

export interface AuditLogEntry {
  id: string;
  userId: string | null;
  userEmail: string | null;
  action: AuditAction;
  entityName: string;
  entityId: string | null;
  oldValues: string | null;
  newValues: string | null;
  ipAddress: string;
  createdAtUtc: string;
}

export interface UserSummary {
  id: string;
  email: string;
  fullName: string;
  roles: Role[];
  lockedOut: boolean;
}

export interface AdminStats {
  totalUsers: number;
  totalProducts: number;
  totalCategories: number;
  usersByRole: Record<string, number>;
  ordersByStatus: Record<string, number>;
  revenueFromPaidOrders: number;
  pendingOrders: number;
}

export interface ApiErrorShape {
  title: string;
  status: number;
  detail?: string;
  errors?: Record<string, string[]>;
}
