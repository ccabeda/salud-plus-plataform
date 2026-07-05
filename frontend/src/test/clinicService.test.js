import { describe, it, expect, vi, beforeEach } from 'vitest'
import { formatPrice, normalizeClinic, normalizeMedicine, getPaymentDetails, createPayment } from '../services/clinicService'

describe('formatPrice', () => {
  it('formatea un numero como ARS', () => {
    const result = formatPrice(1500)
    expect(result).toContain('1.500')
    expect(result).toContain('$')
  })

  it('formatea cero', () => {
    expect(formatPrice(0)).toContain('0')
  })

  it('maneja undefined/null', () => {
    expect(formatPrice(undefined)).toContain('0')
    expect(formatPrice(null)).toContain('0')
  })
})

describe('normalizeClinic', () => {
  it('normaliza con PascalCase', () => {
    const input = { Id: 1, Name: 'Clinica A', Venue: 'Av. Siempre Viva' }
    expect(normalizeClinic(input)).toEqual({
      id: 1, name: 'Clinica A', venue: 'Av. Siempre Viva',
    })
  })

  it('normaliza con camelCase', () => {
    const input = { id: 2, name: 'Clinica B', venue: 'Calle Falsa 123' }
    expect(normalizeClinic(input)).toEqual({
      id: 2, name: 'Clinica B', venue: 'Calle Falsa 123',
    })
  })

  it('fallback para name sin nombre', () => {
    expect(normalizeClinic({ id: 3 }).name).toBe('Clínica sin nombre')
  })

  it('fallback para venue vacio', () => {
    expect(normalizeClinic({ id: 3, name: 'X' }).venue).toBe('')
  })
})

describe('normalizeMedicine', () => {
  it('normaliza medicina con PascalCase', () => {
    const input = { Id: 1, Name: 'Paracetamol', Concentration: 500, Unit: 'mg', Description: 'Para la fiebre' }
    expect(normalizeMedicine(input)).toEqual({
      id: 1, name: 'Paracetamol', concentration: 500, unit: 'mg', description: 'Para la fiebre',
    })
  })

  it('fallback para name', () => {
    expect(normalizeMedicine({}).name).toBe('Medicamento sin nombre')
  })
})

describe('getPaymentDetails', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('retorna datos cuando la respuesta es exitosa', async () => {
    const mockData = { appointmentId: 'abc', price: 1000, patientLevel: 'Silver', discount: 5 }
    globalThis.fetch = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(mockData),
    })

    const result = await getPaymentDetails('abc', 'token123')
    expect(result).toEqual(mockData)
    expect(globalThis.fetch).toHaveBeenCalledWith(
      expect.stringContaining('/appointments/abc/payment'),
      expect.any(Object),
    )
  })

  it('lanza error cuando la respuesta falla', async () => {
    globalThis.fetch = vi.fn().mockResolvedValue({
      ok: false,
      status: 500,
      headers: { get: () => 'application/json' },
      json: () => Promise.resolve({ message: 'Error interno' }),
    })

    await expect(getPaymentDetails('abc', 'token123')).rejects.toThrow('Error interno')
  })
})

describe('createPayment', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('hace POST a /payments con los datos', async () => {
    const payload = { patientId: 1, professionalId: 2, clinicId: 1, appointmentId: 'abc', appointmentAmount: 1000 }
    const mockResponse = { message: 'Payment created successfully' }
    globalThis.fetch = vi.fn().mockResolvedValue({
      ok: true,
      headers: { get: () => 'application/json' },
      json: () => Promise.resolve(mockResponse),
    })

    const result = await createPayment(payload, 'token123')
    expect(result).toEqual(mockResponse)
    expect(globalThis.fetch).toHaveBeenCalledWith(
      expect.stringContaining('/payments'),
      expect.objectContaining({
        method: 'POST',
        body: JSON.stringify(payload),
      }),
    )
  })

  it('lanza error cuando falla el POST', async () => {
    globalThis.fetch = vi.fn().mockResolvedValue({
      ok: false,
      headers: { get: () => 'application/json' },
      json: () => Promise.resolve({ message: 'Saldo insuficiente' }),
    })

    await expect(createPayment({}, 'token')).rejects.toThrow('Saldo insuficiente')
  })
})
