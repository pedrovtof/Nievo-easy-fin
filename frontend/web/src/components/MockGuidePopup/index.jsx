import React, { useState } from 'react';
import MockGuidePopupView from './View';
import { isMockEnabled } from '../../config/env';
import { getMockState } from '../../services/mockData';

/**
 * Mock Guide Popup Controller
 * Manages the floating action button and dialog state to expose in-memory mock data.
 * Useful for development to copy generated credentials.
 *
 * @returns {JSX.Element|null} The rendered popup or null if not in mock mode.
 */
const MockGuidePopup = () => {
  const [open, setOpen] = useState(false);
  const [mockData, setMockData] = useState(null);

  const handleOpen = () => {
    setMockData(getMockState());
    setOpen(true);
  };

  const handleClose = () => setOpen(false);

  const copyToClipboard = (text) => {
    navigator.clipboard.writeText(text);
  };

  // Only render if in mock mode
  if (!isMockEnabled()) return null;

  return (
    <MockGuidePopupView
      open={open}
      mockData={mockData}
      onOpen={handleOpen}
      onClose={handleClose}
      onCopy={copyToClipboard}
    />
  );
};

export default MockGuidePopup;
