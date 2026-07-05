import { describe, it, expect, vi, beforeEach } from 'vitest'
import { renderHook, act, waitFor } from '@testing-library/react'
import useSecretaryPayment from '../hooks/useSecretaryPayment'

const mockPatients = [
  { id: 1, name: 'Juan', surname: 'Perez', patientId: 1, email: 'juan@test.com' },
  { id: 2, name: 'Ana', surname: 'Gomez', patientId: 2, email: 'ana@test.com' },
]

const mockAppointments = [
  {
    id: 'appt-1', appointmentId: 'appt-1',
    professionalId: 10, patientId: 1,
    startAt: new Date().toISOString(),
    endAt: new Date(Date.now() + 3600000).toISOString(),
  },
]

const mockProfessionals = [
  { professionalId: 10, name: 'Dr. Lopez', surname: '', specialityName: 'Kinesiologia', fullName: 'Dr. Lopez' },
]

const mockPaymentDetails = {
  appointmentId: 'appt-1', price: 1000, discount: 10, patientLevel: 'Gold',
}

const mockTriggerAlert = vi.fn()

vi.mock('../services/authStorageService', () => ({
  getAuthToken: () => 'mock-token',
}))

vi.mock('../services/appointmentService', () => ({
  fetchActiveAppointmentsByPatient: vi.fn(),
}))

vi.mock('../services/accountService', () => ({
  fetchProfessionalsByIds: vi.fn(),
}))

vi.mock('../services/clinicService', () => ({
  getPaymentDetails: vi.fn(),
  createPayment: vi.fn(),
}))

const appointmentService = await import('../services/appointmentService')
const accountService = await import('../services/accountService')
const clinicService = await import('../services/clinicService')

describe('useSecretaryPayment', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    mockTriggerAlert.mockClear()
  })

  it('inicializa con valores por defecto', () => {
    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    expect(result.current.patientId).toBe('')
    expect(result.current.appointments).toEqual([])
    expect(result.current.loading).toBe(false)
    expect(result.current.error).toBe('')
    expect(result.current.selectedAppointment).toBeNull()
    expect(result.current.paymentDetails).toBeNull()
    expect(result.current.isConfirmingPayment).toBe(false)
    expect(result.current.paymentSuccess).toBe('')
  })

  it('selectedPatient es null cuando no hay patientId', () => {
    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))
    expect(result.current.selectedPatient).toBeNull()
  })

  it('selectedPatient encuentra al paciente por id', () => {
    const { result, rerender } = renderHook(
      (props) => useSecretaryPayment(props),
      { initialProps: { patients: mockPatients } },
    )
    act(() => { result.current.setPatientId('1') })
    rerender({ patients: mockPatients })
    expect(result.current.selectedPatient).toEqual(mockPatients[0])
  })

  it('searchAppointments muestra error si no hay paciente seleccionado', async () => {
    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))
    act(() => { result.current.setPatientId('') })

    await act(async () => {
      await result.current.searchAppointments('')
    })

    expect(result.current.appointments).toEqual([])
    expect(result.current.error).toContain('Seleccioná un paciente')
  })

  it('searchAppointments carga turnos de hoy y profesionales', async () => {
    appointmentService.fetchActiveAppointmentsByPatient.mockResolvedValue(mockAppointments)
    accountService.fetchProfessionalsByIds.mockResolvedValue(mockProfessionals)

    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    await act(async () => {
      await result.current.searchAppointments('1')
    })

    expect(appointmentService.fetchActiveAppointmentsByPatient).toHaveBeenCalledWith(1, 'mock-token')
    expect(accountService.fetchProfessionalsByIds).toHaveBeenCalledWith([10])
    expect(result.current.patientId).toBe('1')
    expect(result.current.appointments.length).toBeGreaterThan(0)
    expect(result.current.loading).toBe(false)
  })

  it('searchAppointments maneja error en la API', async () => {
    appointmentService.fetchActiveAppointmentsByPatient.mockRejectedValue(new Error('Error de red'))

    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    await act(async () => {
      await result.current.searchAppointments('1')
    })

    expect(result.current.appointments).toEqual([])
    expect(result.current.error).toContain('Error de red')
  })

  it('searchAppointments resetea seleccion previa', async () => {
    appointmentService.fetchActiveAppointmentsByPatient.mockResolvedValue(mockAppointments)
    accountService.fetchProfessionalsByIds.mockResolvedValue(mockProfessionals)

    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    await act(async () => {
      await result.current.searchAppointments('1')
    })

    const appointment = result.current.appointments[0]
    await act(async () => {
      await result.current.selectAppointment(appointment)
    })

    expect(result.current.selectedAppointment).not.toBeNull()
    expect(result.current.paymentDetails).not.toBeNull()

    await act(async () => {
      await result.current.searchAppointments('2')
    })

    expect(result.current.selectedAppointment).toBeNull()
    expect(result.current.paymentDetails).toBeNull()
  })

  it('selectAppointment obtiene detalles del pago', async () => {
    clinicService.getPaymentDetails.mockResolvedValue(mockPaymentDetails)
    appointmentService.fetchActiveAppointmentsByPatient.mockResolvedValue(mockAppointments)
    accountService.fetchProfessionalsByIds.mockResolvedValue(mockProfessionals)

    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    await act(async () => {
      await result.current.searchAppointments('1')
    })

    const appointment = result.current.appointments[0]
    expect(appointment).toBeDefined()

    await act(async () => {
      await result.current.selectAppointment(appointment)
    })

    expect(clinicService.getPaymentDetails).toHaveBeenCalledWith(appointment.id, 'mock-token')
    expect(result.current.selectedAppointment).toBe(appointment)
    expect(result.current.paymentDetails).not.toBeNull()
    expect(result.current.paymentDetails.patientLevel).toBe('Oro')
  })

  it('selectAppointment maneja error', async () => {
    clinicService.getPaymentDetails.mockRejectedValue(new Error('No se pudo obtener'))

    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients }))

    await act(async () => {
      await result.current.selectAppointment({ id: 'x', patientId: 1 })
    })

    expect(result.current.error).toContain('No se pudo obtener')
    expect(result.current.paymentDetails).toBeNull()
  })

  it('confirmPayment reclama si no hay turno seleccionado', async () => {
    const { result } = renderHook(() => useSecretaryPayment({ patients: mockPatients, triggerAlert: mockTriggerAlert }))

    await act(async () => {
      await result.current.confirmPayment()
    })

    expect(result.current.error).toContain('Seleccioná un turno')
    expect(clinicService.createPayment).not.toHaveBeenCalled()
  })

  it('confirmPayment crea pago y remueve turno de la lista', async () => {
    clinicService.createPayment.mockResolvedValue({ message: 'ok' })
    clinicService.getPaymentDetails.mockResolvedValue(mockPaymentDetails)
    appointmentService.fetchActiveAppointmentsByPatient.mockResolvedValue(mockAppointments)
    accountService.fetchProfessionalsByIds.mockResolvedValue(mockProfessionals)

    const { result } = renderHook(() =>
      useSecretaryPayment({ patients: mockPatients, storedUser: { clinicId: 1 }, triggerAlert: mockTriggerAlert }),
    )

    await act(async () => { await result.current.searchAppointments('1') })
    const appointment = result.current.appointments[0]
    await act(async () => { await result.current.selectAppointment(appointment) })
    await act(async () => { await result.current.confirmPayment() })

    expect(clinicService.createPayment).toHaveBeenCalledTimes(1)
    expect(clinicService.createPayment).toHaveBeenCalledWith(
      expect.objectContaining({
        patientId: 1,
        appointmentId: appointment.id,
        clinicId: 1,
      }),
      'mock-token',
    )
    expect(result.current.appointments).toHaveLength(0)
    expect(mockTriggerAlert).toHaveBeenCalledWith('Pago confirmado correctamente.')
  })

  it('confirmPayment previene doble clic', async () => {
    clinicService.createPayment.mockResolvedValue({ message: 'ok' })
    clinicService.getPaymentDetails.mockResolvedValue(mockPaymentDetails)
    appointmentService.fetchActiveAppointmentsByPatient.mockResolvedValue(mockAppointments)
    accountService.fetchProfessionalsByIds.mockResolvedValue(mockProfessionals)

    const { result } = renderHook(() =>
      useSecretaryPayment({ patients: mockPatients, storedUser: { clinicId: 1 }, triggerAlert: mockTriggerAlert }),
    )

    await act(async () => { await result.current.searchAppointments('1') })
    const appointment = result.current.appointments[0]
    await act(async () => { await result.current.selectAppointment(appointment) })

    await act(async () => { await Promise.all([result.current.confirmPayment(), result.current.confirmPayment()]) })

    expect(clinicService.createPayment).toHaveBeenCalledTimes(1)
  })
})
