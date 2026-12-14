namespace GMForce.Emails.Models;

/// <summary>A Google OAuth client and the refresh token a Gmail account granted it for the https://mail.google.com/ scope.</summary>
public record GoogleOAuthSettings(string ClientId, string ClientSecret, string RefreshToken);
