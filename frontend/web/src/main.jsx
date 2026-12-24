/**
 * Main Entry Point
 * Initializes the React application, strict mode, and injects the global mock overlay.
 */
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { GoogleOAuthProvider } from '@react-oauth/google';
import CssBaseline from '@mui/material/CssBaseline';
import { ThemeContextProvider } from './context/ThemeContext';
import { LanguageProvider } from './core/global/i18n/LanguageContext';
import './index.css';
import App from './App.jsx';
import { getEnv } from './config/env';
import MockGuidePopup from './components/MockGuidePopup';

const googleClientId = getEnv('VITE_GOOGLE_CLIENT_ID', 'dummy_client_id');

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <GoogleOAuthProvider clientId={googleClientId}>
      <ThemeContextProvider>
        <LanguageProvider>
          <CssBaseline />
          <App />
          <MockGuidePopup />
        </LanguageProvider>
      </ThemeContextProvider>
    </GoogleOAuthProvider>
  </StrictMode>,
);
