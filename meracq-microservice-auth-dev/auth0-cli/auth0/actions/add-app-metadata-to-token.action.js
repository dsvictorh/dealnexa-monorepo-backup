exports.onExecutePostLogin = async (event, api) => {
  // Set custom claims on Access Token (for API authorization)
  api.accessToken.setCustomClaim("email", event.user.email);
  api.accessToken.setCustomClaim("name", event.user.name);
  api.accessToken.setCustomClaim("email_verified", event.user.email_verified);
};