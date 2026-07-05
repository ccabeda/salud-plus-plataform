import { useEffect, useState } from 'react';
import { fetchAbandonments, fetchMonthlyAppointments } from '../services/adminService';

export default function useAdminDashboardMetrics(year, month) {
  const [metrics, setMetrics] = useState({ abandonments: null, appointments: null });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;

    const load = async () => {
      setLoading(true);
      setError(null);

      try {
        const [abandonments, appointments] = await Promise.all([
          fetchAbandonments(year, month),
          fetchMonthlyAppointments(year, month),
        ]);

        if (!cancelled) {
          setMetrics({ abandonments, appointments });
        }
      } catch (err) {
        if (!cancelled) {
          setError(err.message);
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    };

    load();

    return () => { cancelled = true; };
  }, [year, month]);

  return { metrics, loading, error };
}
