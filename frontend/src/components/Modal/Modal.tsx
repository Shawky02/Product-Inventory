import type { ReactNode } from 'react'
import './Modal.scss'

interface ModalProps {
  title: string
  onClose: () => void
  children: ReactNode
}

export function Modal({ title, onClose, children }: ModalProps) {
  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" role="dialog" aria-modal="true" onClick={(event) => event.stopPropagation()}>
        <header className="modal__header">
          <h2 className="modal__title">{title}</h2>
          <button className="modal__close" aria-label="Close" onClick={onClose}>
            &times;
          </button>
        </header>
        <div className="modal__body">{children}</div>
      </div>
    </div>
  )
}
