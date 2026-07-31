export interface Product {
  id: string
  name: string
  categoryId: string
  category: string
  price: number
  stockQuantity: number
  createdAtUtc: string
  updatedAtUtc: string | null
}

export interface ProductFormValues {
  name: string
  category: string
  price: number
  stockQuantity: number
}
