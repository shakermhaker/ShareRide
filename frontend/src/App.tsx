import { Route, Routes } from 'react-router'
import { privacyNotice, termsOfUse } from './legal/documents'
import HomePage from './pages/HomePage'
import LegalDocumentPage from './pages/LegalDocumentPage'
import LoginPage from './pages/LoginPage'
import NotFoundPage from './pages/NotFoundPage'
import RegisterPage from './pages/RegisterPage'
import VerifyPage from './pages/VerifyPage'
import GuestRoute from './auth/GuestRoute'
import ProtectedRoute from './auth/ProtectedRoute'
import AppLayout from './components/AppLayout'
import ComingSoonPage from './pages/ComingSoonPage'
import ProfilePage from './pages/ProfilePage'

function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route path="/" element={<HomePage />} />
        <Route element={<ProtectedRoute />}>
          <Route path="/rides" element={<ComingSoonPage title="Your rides" description="Your past rides will be here." />} />
          <Route path="/chats" element={<ComingSoonPage title="Chats" description="Messages with your ride partners will be here." />} />
          <Route path="/profile" element={<ProfilePage />} />
        </Route>
        <Route element={<GuestRoute />}>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/verify" element={<VerifyPage />} />
        </Route>
        <Route path="/privacy" element={<LegalDocumentPage document={privacyNotice} />} />
        <Route path="/terms" element={<LegalDocumentPage document={termsOfUse} />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}

export default App
