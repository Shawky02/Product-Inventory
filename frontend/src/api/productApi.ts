import { httpClient } from './httpClient'
import type { Product, ProductFormValues } from '../types/product'

const RESOURCE_PATH = '/products'

export const productApi = {
  getAll: () => httpClient.get<Product[]>(RESOURCE_PATH),

  getCategories: () => httpClient.get<string[]>(`${RESOURCE_PATH}/categories`),

  create: (values: ProductFormValues) => httpClient.post<Product>(RESOURCE_PATH, values),

  update: (id: string, values: ProductFormValues) =>
    httpClient.put<Product>(`${RESOURCE_PATH}/${id}`, values),

  remove: (id: string) => httpClient.delete(`${RESOURCE_PATH}/${id}`),
}
