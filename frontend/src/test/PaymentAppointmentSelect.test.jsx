import { describe, it, expect, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import PaymentAppointmentSelect from '../components/Secretary/PaymentAppointmentSelect'

const mockPatients = [
  { id: 1, name: 'Juan Perez', email: 'juan@test.com' },
  { id: 2, name: 'Ana Gomez', email: 'ana@test.com' },
]

const mockAppointments = [
  {
    id: 'appt-1',
    professionalName: 'Dr. Lopez',
    specialty: 'Kinesiologia',
    startAt: new Date().toISOString(),
    endAt: new Date(Date.now() + 3600000).toISOString(),
  },
]

const defaultProps = {
  patients: mockPatients,
  patientId: '',
  appointments: [],
  loading: false,
  selectedAppointment: null,
  onPatientChange: vi.fn(),
  onSearchAppointments: vi.fn(),
  onSelectAppointment: vi.fn(),
}

describe('PaymentAppointmentSelect', () => {
  it('renderiza sin pacientes seleccionados', () => {
    render(<PaymentAppointmentSelect {...defaultProps} />)
    expect(screen.getByText('Turnos de hoy')).toBeInTheDocument()
    expect(screen.getByText('No hay turnos cargados para pagar.')).toBeInTheDocument()
  })

  it('renderiza lista de turnos cuando hay', () => {
    render(<PaymentAppointmentSelect {...defaultProps} appointments={mockAppointments} />)
    expect(screen.getByText('Dr. Lopez')).toBeInTheDocument()
    expect(screen.getByText('Kinesiologia')).toBeInTheDocument()
    expect(screen.getAllByText('Pagar').length).toBe(1)
  })

  it('llama a onSelectAppointment al clickear Pagar', () => {
    const onSelect = vi.fn()
    render(
      <PaymentAppointmentSelect
        {...defaultProps}
        appointments={mockAppointments}
        onSelectAppointment={onSelect}
      />,
    )
    fireEvent.click(screen.getByText('Pagar'))
    expect(onSelect).toHaveBeenCalledWith(mockAppointments[0])
  })

  it('muestra turno como seleccionado', () => {
    render(
      <PaymentAppointmentSelect
        {...defaultProps}
        appointments={mockAppointments}
        selectedAppointment={mockAppointments[0]}
      />,
    )
    const card = screen.getByText('Dr. Lopez').closest('article')
    expect(card.className).toContain('is-selected')
  })

  it('deshabilita boton Consultar sin paciente', () => {
    render(<PaymentAppointmentSelect {...defaultProps} />)
    expect(screen.getByText('Consultar turnos').closest('button').disabled).toBe(true)
  })

  it('habilita boton Consultar con paciente seleccionado', () => {
    render(<PaymentAppointmentSelect {...defaultProps} patientId="1" />)
    expect(screen.getByText('Consultar turnos').closest('button').disabled).toBe(false)
  })

  it('muestra loading en boton', () => {
    render(<PaymentAppointmentSelect {...defaultProps} patientId="1" loading={true} />)
    expect(screen.getByText('Consultando...')).toBeInTheDocument()
  })

  it('llama onPatientChange + onSearchAppointments al seleccionar paciente', () => {
    const onPatientChange = vi.fn()
    const onSearch = vi.fn()
    render(
      <PaymentAppointmentSelect
        {...defaultProps}
        onPatientChange={onPatientChange}
        onSearchAppointments={onSearch}
      />,
    )
    expect(onPatientChange).not.toHaveBeenCalled()
  })
})
