import type { Product } from '../../types/product'
import './ProductTable.scss'

interface ProductTableProps {
  products: Product[]
  canManage: boolean
  onEdit: (product: Product) => void
  onDelete: (product: Product) => void
}

const priceFormatter = new Intl.NumberFormat('en-US', {
  style: 'currency',
  currency: 'USD',
})

export function ProductTable({ products, canManage, onEdit, onDelete }: ProductTableProps) {
  if (products.length === 0) {
    return <p className="product-table__empty">No products yet. Add your first one.</p>
  }

  return (
    <table className="product-table">
      <thead>
        <tr>
          <th>Name</th>
          <th>Category</th>
          <th className="product-table__numeric">Price</th>
          <th className="product-table__numeric">Stock</th>
          {canManage && <th className="product-table__actions-header">Actions</th>}
        </tr>
      </thead>
      <tbody>
        {products.map((product) => (
          <tr key={product.id}>
            <td>{product.name}</td>
            <td>
              <span className="product-table__badge">{product.category}</span>
            </td>
            <td className="product-table__numeric">{priceFormatter.format(product.price)}</td>
            <td className="product-table__numeric">{product.stockQuantity}</td>
            {canManage && (
              <td>
                <div className="product-table__actions">
                  <button className="button button--ghost" onClick={() => onEdit(product)}>
                    Edit
                  </button>
                  <button className="button button--danger" onClick={() => onDelete(product)}>
                    Delete
                  </button>
                </div>
              </td>
            )}
          </tr>
        ))}
      </tbody>
    </table>
  )
}
