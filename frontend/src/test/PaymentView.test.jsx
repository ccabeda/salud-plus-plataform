import { describe, it, expect, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import PaymentView from '../components/Secretary/PaymentView'

const mockPayment = {
  patientId: '1',
  setPatientId: vi.fn(),
  selectedPatient: { id: 1, name: 'Juan', surname: 'Perez' },
  appointments: [],
  loading: false,
  error: '',
  selectedAppointment: null,
  paymentDetails: null,
  isConfirmingPayment: false,
  paymentSuccess: '',
  setError: vi.fn(),
  searchAppointments: vi.fn(),
  selectAppointment: vi.fn(),
  confirmPayment: vi.fn(),
}

vi.mock('../hooks/useSecretaryPayment', () => ({
  default: () => mockPayment,
}))

const defaultProps = {
  patients: [{ id: 1, name: 'Juan', surname: 'Perez' }],
  storedUser: { clinicId: 1 },
  triggerAlert: vi.fn(),
}

describe('PaymentView', () => {
  it('renderiza el titulo y el kicker', () => {
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Pagos de turnos')).toBeInTheDocument()
    expect(screen.getByText('Caja')).toBeInTheDocument()
  })

  it('muestra mensaje de error cuando hay error', () => {
    mockPayment.error = 'Error de conexion'
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText(/Error de conexion/)).toBeInTheDocument()
    mockPayment.error = ''
  })

  it('muestra success cuando paymentSuccess tiene valor', () => {
    mockPayment.paymentSuccess = 'Pago confirmado'
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Pago confirmado')).toBeInTheDocument()
    mockPayment.paymentSuccess = ''
  })

  it('muestra resumen vacio cuando no hay detalles', () => {
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Elegí un turno para ver el importe final.')).toBeInTheDocument()
  })

  it('muestra detalle del pago cuando existen paymentDetails', () => {
    mockPayment.paymentDetails = {
      patientLevel: 'Oro',
      originalPrice: 1000,
      discount: 100,
      price: 900,
      isFree: false,
    }
    mockPayment.selectedAppointment = {
      patientName: 'Juan Perez',
      professionalName: 'Dr. Lopez',
    }
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Oro')).toBeInTheDocument()
    expect(screen.getByText('Confirmar pago')).toBeInTheDocument()
    mockPayment.paymentDetails = null
    mockPayment.selectedAppointment = null
  })

  it('muestra "Sin cargo" cuando isFree es true', () => {
    mockPayment.paymentDetails = {
      patientLevel: 'Platino',
      originalPrice: 1000,
      discount: 1000,
      price: 0,
      isFree: true,
    }
    mockPayment.selectedAppointment = {
      patientName: 'Juan Perez',
      professionalName: 'Dr. Lopez',
    }
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Sin cargo')).toBeInTheDocument()
    mockPayment.paymentDetails = null
    mockPayment.selectedAppointment = null
  })

  it('confirma pago al clickear el boton', () => {
    mockPayment.paymentDetails = {
      patientLevel: 'Bronce',
      originalPrice: 1000,
      discount: 0,
      price: 1000,
      isFree: false,
    }
    mockPayment.selectedAppointment = {
      patientName: 'Juan Perez',
      professionalName: 'Dr. Lopez',
    }
    render(<PaymentView {...defaultProps} />)
    fireEvent.click(screen.getByText('Confirmar pago'))
    expect(mockPayment.confirmPayment).toHaveBeenCalledTimes(1)
    mockPayment.paymentDetails = null
    mockPayment.selectedAppointment = null
  })

  it('deshabilita boton durante confirmacion', () => {
    mockPayment.isConfirmingPayment = true
    mockPayment.paymentDetails = {
      patientLevel: 'Bronce',
      originalPrice: 1000,
      discount: 0,
      price: 1000,
      isFree: false,
    }
    mockPayment.selectedAppointment = {
      patientName: 'Juan Perez',
      professionalName: 'Dr. Lopez',
    }
    render(<PaymentView {...defaultProps} />)
    expect(screen.getByText('Confirmando...')).toBeInTheDocument()
    expect(screen.getByText('Confirmando...').closest('button').disabled).toBe(true)
    mockPayment.isConfirmingPayment = false
    mockPayment.paymentDetails = null
    mockPayment.selectedAppointment = null
  })
})
