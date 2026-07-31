import { useId, useState, type FormEvent } from 'react'
import type { Product, ProductFormValues } from '../../types/product'
import './ProductForm.scss'

interface ProductFormProps {
  initialProduct?: Product
  categories: string[]
  onSubmit: (values: ProductFormValues) => Promise<void>
  onCancel: () => void
}

const EMPTY_FORM: ProductFormValues = {
  name: '',
  category: '',
  price: 0,
  stockQuantity: 0,
}

export function ProductForm({ initialProduct, categories, onSubmit, onCancel }: ProductFormProps) {
  const [values, setValues] = useState<ProductFormValues>(
    initialProduct ? toFormValues(initialProduct) : EMPTY_FORM,
  )
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [submitError, setSubmitError] = useState<string | null>(null)
  const categoryListId = useId()
  const isEditing = Boolean(initialProduct)

  const handleChange = (field: keyof ProductFormValues, rawValue: string) => {
    const isNumericField = field === 'price' || field === 'stockQuantity'
    setValues((current) => ({
      ...current,
      [field]: isNumericField ? Number(rawValue) : rawValue,
    }))
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setIsSubmitting(true)
    setSubmitError(null)
    try {
      await onSubmit(values)
    } catch (error) {
      setSubmitError(error instanceof Error ? error.message : 'Failed to save the product.')
      setIsSubmitting(false)
    }
  }

  return (
    <form className="product-form" onSubmit={handleSubmit}>
      <label className="product-form__field">
        <span>Name</span>
        <input
          value={values.name}
          onChange={(event) => handleChange('name', event.target.value)}
          required
          minLength={2}
          maxLength={120}
        />
      </label>

      <label className="product-form__field">
        <span>Category</span>
        <input
          value={values.category}
          onChange={(event) => handleChange('category', event.target.value)}
          list={categoryListId}
          placeholder="Choose an existing category or type a new one"
          required
          minLength={2}
          maxLength={80}
        />
        <datalist id={categoryListId}>
          {categories.map((category) => (
            <option key={category} value={category} />
          ))}
        </datalist>
      </label>

      <div className="product-form__row">
        <label className="product-form__field">
          <span>Price</span>
          <input
            type="number"
            step="0.01"
            min="0.01"
            value={values.price}
            onChange={(event) => handleChange('price', event.target.value)}
            required
          />
        </label>

        <label className="product-form__field">
          <span>Stock</span>
          <input
            type="number"
            min={isEditing ? '0' : '1'}
            value={values.stockQuantity}
            onChange={(event) => handleChange('stockQuantity', event.target.value)}
            required
          />
        </label>
      </div>

      {submitError && <p className="product-form__error">{submitError}</p>}

      <div className="product-form__actions">
        <button type="button" className="button button--ghost" onClick={onCancel} disabled={isSubmitting}>
          Cancel
        </button>
        <button type="submit" className="button button--primary" disabled={isSubmitting}>
          {isSubmitting ? 'Saving…' : 'Save product'}
        </button>
      </div>
    </form>
  )
}

function toFormValues(product: Product): ProductFormValues {
  return {
    name: product.name,
    category: product.category,
    price: product.price,
    stockQuantity: product.stockQuantity,
  }
}
