import { Suspense, lazy } from 'react';
import ProtectedRoute from './components/ProtectedRoute.jsx';

const UserDashboard = lazy(() => import('./UserDashboard.jsx'));
const ClinicAffiliationHome = lazy(() => import('./pages/Home/ClinicAffiliationHome.jsx'));
const LoginPage = lazy(() => import('./pages/Login/LoginPage.jsx'));
const ForgotPasswordPage = lazy(() => import('./pages/Login/ForgotPasswordPage.jsx'));
const ResetPasswordPage = lazy(() => import('./pages/Login/ResetPasswordPage.jsx'));
const TodayPatientAssistancePage = lazy(() => import('./pages/Patient/TodayPatientAssistancePage.jsx'));
const SecretaryDashboard = lazy(() => import('./pages/Dashboard/SecretaryDashboard.jsx'));
const DoctorDashboard = lazy(() => import('./pages/Dashboard/DoctorDashboard.jsx'));
const AdminDashboard = lazy(() => import('./pages/Dashboard/AdminDashboard.jsx'));

const routes = {
  '/inicio': <ClinicAffiliationHome />,
  '/login': <LoginPage />,
  '/forgot-password': <ForgotPasswordPage />,
  '/reset-password': <ResetPasswordPage />,
  '/todayPatientAssistance': <TodayPatientAssistancePage />,
  '/user': <UserDashboard />,
  '/secretary': (
    <ProtectedRoute roles={['Secretary']}>
      <SecretaryDashboard />
    </ProtectedRoute>
  ),
  '/doctor': (
    <ProtectedRoute roles={['Professional']}>
      <DoctorDashboard />
    </ProtectedRoute>
  ),
  '/admin': (
    <ProtectedRoute roles={['Admin', 'Administrator']}>
      <AdminDashboard />
    </ProtectedRoute>
  ),
};

export default function App() {
  if (!routes[window.location.pathname]) {
    window.location.replace('/inicio');
  }

  const currentRoute = routes[window.location.pathname] ?? <ClinicAffiliationHome />;

  return (
    <Suspense fallback={<div className="app-loading">Cargando...</div>}>
      {currentRoute}
    </Suspense>
  );
}
