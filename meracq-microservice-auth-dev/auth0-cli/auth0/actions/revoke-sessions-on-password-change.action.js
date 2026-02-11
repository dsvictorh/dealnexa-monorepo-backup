const axios = require('axios');

const revokeUserSessions = async (event, api) => {
  // Cache the Management API token globally to avoid repeated token fetching
  if (!global.managementToken || Date.now() > global.managementTokenExpiry) {
    const { data } = await axios.post(`https://${event.secrets.AUTH0_DOMAIN}/oauth/token`, {
      client_id: event.secrets.MGMT_CLIENT_ID,
      client_secret: event.secrets.MGMT_CLIENT_SECRET,
      audience: `https://${event.secrets.AUTH0_DOMAIN}/api/v2/`,
      grant_type: 'client_credentials'
    }, {
      headers: { 'content-type': 'application/json' }
    });
    
    global.managementToken = data.access_token;
    global.managementTokenExpiry = Date.now() + (data.expires_in * 1000);
  }

  // Use cached Management API token
  const mgmtToken = global.managementToken;

  // Revoke all grants (refresh tokens) for this user
  await axios.delete(`https://${event.secrets.AUTH0_DOMAIN}/api/v2/grants`, {
    headers: {
      'Authorization': `Bearer ${mgmtToken}`,
      'content-type': 'application/json'
    },
    params: {
      user_id: event.user.user_id
    }
  });

  console.log(`Revoked all sessions for user ${event.user.user_id}`);
};

// Export for both triggers
exports.onExecutePostChangePassword = revokeUserSessions;
exports.onExecutePostChallenge = revokeUserSessions;
