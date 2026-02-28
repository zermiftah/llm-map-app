/**
 * API Routes
 * Defines all API endpoints and connects them to controllers
 */

const express = require('express');
const router = express.Router();

// Middleware
const rateLimiter = require('../middleware/rateLimiter');
const validator = require('../middleware/validator');

// Controllers
const chatController = require('../controllers/chat.controller');
const locationController = require('../controllers/location.controller');
const geocodeController = require('../controllers/geocode.controller');

// Services (for health check)
const ollamaService = require('../services/ollama.service');

// Apply rate limiting to all API routes
router.use(rateLimiter);

/**
 * Health Check Endpoint
 * GET /api/health
 * Returns the health status of the API and Ollama service
 */
router.get('/health', async (req, res) => {
  try {
    const isHealthy = await ollamaService.checkHealth();
    
    if (isHealthy) {
      res.json({ 
        status: 'healthy',
        ollama: 'connected',
        timestamp: new Date().toISOString()
      });
    } else {
      res.status(503).json({ 
        status: 'unhealthy',
        ollama: 'disconnected',
        timestamp: new Date().toISOString()
      });
    }
  } catch (error) {
    res.status(503).json({ 
      status: 'error',
      message: error.message,
      timestamp: new Date().toISOString()
    });
  }
});

/**
 * Location Detection Endpoint
 * GET /api/detect-location
 * Detects user's location based on IP address
 */
router.get('/detect-location', locationController.detectLocation);

/**
 * Chat Endpoint (Main LLM Interaction)
 * POST /api/chat
 * Body: { message, context?, userLocation? }
 * Processes user messages and returns location recommendations
 */
router.post('/chat', validator.validateChatRequest, chatController.chat);

/**
 * Geocoding Endpoint
 * GET /api/geocode?query=address
 * Converts address to coordinates
 */
router.get('/geocode', validator.validateGeocodeRequest, geocodeController.geocode);

/**
 * Reverse Geocoding Endpoint
 * GET /api/reverse-geocode?lat=xxx&lon=xxx
 * Converts coordinates to address
 */
router.get('/reverse-geocode', validator.validateReverseGeocodeRequest, geocodeController.reverseGeocode);

module.exports = router;