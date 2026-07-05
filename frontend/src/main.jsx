import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import 'react-datepicker/dist/react-datepicker.css'
import './index.css'
import UserDashboard from './UserDashboard.jsx'
import ClinicAffiliationHome from './pages/Home/ClinicAffiliationHome.jsx'
import LoginPage from './pages/Login/LoginPage.jsx'
import ForgotPasswordPage from './pages/Login/ForgotPasswordPage.jsx'
import ResetPasswordPage from './pages/Login/ResetPasswordPage.jsx'
import TodayPatientAssistancePage from './pages/Patient/TodayPatientAssistancePage.jsx'
import SecretaryDashboard from './pages/Dashboard/SecretaryDashboard.jsx';
import DoctorDashboard from './pages/Dashboard/DoctorDashboard.jsx';
import AdminDashboard from './pages/Dashboard/AdminDashboard.jsx';
import ProtectedRoute from './components/ProtectedRoute.jsx'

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
}

if (!routes[window.location.pathname]) {
  window.location.replace('/inicio')
}

const currentRoute = routes[window.location.pathname] ?? <ClinicAffiliationHome />

createRoot(document.getElementById('root')).render(
  <StrictMode>
    {currentRoute}
  </StrictMode>,
)
