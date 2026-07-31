import { useCallback, useEffect, useState } from 'react'
import { productApi } from '../api/productApi'
import type { Product, ProductFormValues } from '../types/product'

interface UseProductsResult {
  products: Product[]
  categories: string[]
  isLoading: boolean
  error: string | null
  createProduct: (values: ProductFormValues) => Promise<void>
  updateProduct: (id: string, values: ProductFormValues) => Promise<void>
  deleteProduct: (id: string) => Promise<void>
}

export function useProducts(): UseProductsResult {
  const [products, setProducts] = useState<Product[]>([])
  const [categories, setCategories] = useState<string[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const loadProducts = useCallback(async () => {
    setIsLoading(true)
    setError(null)
    try {
      const [loadedProducts, loadedCategories] = await Promise.all([
        productApi.getAll(),
        productApi.getCategories(),
      ])
      setProducts(loadedProducts)
      setCategories(loadedCategories)
    } catch (loadError) {
      setError(resolveErrorMessage(loadError))
    } finally {
      setIsLoading(false)
    }
  }, [])

  useEffect(() => {
    void loadProducts()
  }, [loadProducts])

  const refreshCategories = useCallback(async () => {
    setCategories(await productApi.getCategories())
  }, [])

  const createProduct = useCallback(
    async (values: ProductFormValues) => {
      const created = await productApi.create(values)
      setProducts((current) => [created, ...current])
      await refreshCategories()
    },
    [refreshCategories],
  )

  const updateProduct = useCallback(
    async (id: string, values: ProductFormValues) => {
      const updated = await productApi.update(id, values)
      setProducts((current) => current.map((product) => (product.id === id ? updated : product)))
      await refreshCategories()
    },
    [refreshCategories],
  )

  const deleteProduct = useCallback(async (id: string) => {
    await productApi.remove(id)
    setProducts((current) => current.filter((product) => product.id !== id))
  }, [])

  return { products, categories, isLoading, error, createProduct, updateProduct, deleteProduct }
}

function resolveErrorMessage(error: unknown): string {
  return error instanceof Error ? error.message : 'Something went wrong.'
}
