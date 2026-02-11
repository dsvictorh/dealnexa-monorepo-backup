exports.onExecutePostLogin = async (event, api) => {
  // Only enforce MFA if email is verified && event is not refresh session
  if (event.user.email_verified && event.transaction.protocol !== "oauth2-refresh-token") {
    api.multifactor.enable("guardian");
  }
};
