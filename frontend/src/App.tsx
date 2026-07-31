import { useState } from 'react'
import { ProductTable } from './components/ProductTable/ProductTable'
import { ProductForm } from './components/ProductForm/ProductForm'
import { Modal } from './components/Modal/Modal'
import { useProducts } from './hooks/useProducts'
import { useAuth } from './auth/AuthContext'
import type { Product, ProductFormValues } from './types/product'
import './App.scss'

type DialogState =
  | { mode: 'closed' }
  | { mode: 'create' }
  | { mode: 'edit'; product: Product }

function App() {
  const { products, categories, isLoading, error, createProduct, updateProduct, deleteProduct } =
    useProducts()
  const { isInitializing, isAuthenticated, displayName, login, logout } = useAuth()
  const [dialog, setDialog] = useState<DialogState>({ mode: 'closed' })

  const closeDialog = () => setDialog({ mode: 'closed' })

  const handleSubmit = async (values: ProductFormValues) => {
    if (dialog.mode === 'edit') {
      await updateProduct(dialog.product.id, values)
    } else {
      await createProduct(values)
    }
    closeDialog()
  }

  const handleDelete = async (product: Product) => {
    if (window.confirm(`Delete "${product.name}"?`)) {
      await deleteProduct(product.id)
    }
  }

  return (
    <div className="app">
      <div className="app__container">
        <header className="app__header">
          <div>
            <h1 className="app__title">Product Inventory</h1>
            <p className="app__subtitle">Manage your catalog — create, update and remove products.</p>
          </div>
          <div className="app__actions">
            {!isInitializing && isAuthenticated && (
              <>
                <span className="app__user">{displayName}</span>
                <button className="button button--ghost" onClick={() => void logout()}>
                  Sign out
                </button>
                <button className="button button--primary" onClick={() => setDialog({ mode: 'create' })}>
                  + Add product
                </button>
              </>
            )}
            {!isInitializing && !isAuthenticated && (
              <button className="button button--primary" onClick={() => void login()}>
                Sign in
              </button>
            )}
          </div>
        </header>

        {!isInitializing && !isAuthenticated && (
          <p className="app__notice">You are viewing in read-only mode. Sign in to manage products.</p>
        )}

        <main className="app__panel">
          {isLoading && <p className="app__status">Loading products…</p>}
          {error && <p className="app__status app__status--error">{error}</p>}
          {!isLoading && !error && (
            <ProductTable
              products={products}
              canManage={isAuthenticated}
              onEdit={(product) => setDialog({ mode: 'edit', product })}
              onDelete={handleDelete}
            />
          )}
        </main>
      </div>

      {dialog.mode !== 'closed' && (
        <Modal title={dialog.mode === 'edit' ? 'Edit product' : 'Add product'} onClose={closeDialog}>
          <ProductForm
            initialProduct={dialog.mode === 'edit' ? dialog.product : undefined}
            categories={categories}
            onSubmit={handleSubmit}
            onCancel={closeDialog}
          />
        </Modal>
      )}
    </div>
  )
}

export default App
