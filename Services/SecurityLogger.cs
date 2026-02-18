namespace SafeVault.Services
{
    public interface ISecurityLogger
    {
        Task LogLoginAttemptAsync(string username, bool success, string? reason = null);
        Task LogLogoutAsync(string username);
        Task LogAccessAsync(string username, string resource, string action);
        Task LogUnauthorizedAccessAsync(string resource, string reason);
        Task LogPasswordChangeAsync(string username);
    }

    public class SecurityLogger : ISecurityLogger
    {
        private readonly ILogger<SecurityLogger> _logger;

        public SecurityLogger(ILogger<SecurityLogger> logger)
        {
            _logger = logger;
        }

        public Task LogLoginAttemptAsync(string username, bool success, string? reason = null)
        {
            if (success)
            {
                _logger.LogInformation(
                    "[SECURITY] Successful login for user: {Username} at {Timestamp}",
                    username,
                    DateTime.UtcNow);
            }
            else
            {
                _logger.LogWarning(
                    "[SECURITY] Failed login attempt for user: {Username}. Reason: {Reason} at {Timestamp}",
                    username,
                    reason ?? "Unknown",
                    DateTime.UtcNow);
            }

            return Task.CompletedTask;
        }

        public Task LogLogoutAsync(string username)
        {
            _logger.LogInformation(
                "[SECURITY] User logout: {Username} at {Timestamp}",
                username,
                DateTime.UtcNow);

            return Task.CompletedTask;
        }

        public Task LogAccessAsync(string username, string resource, string action)
        {
            _logger.LogInformation(
                "[SECURITY] User {Username} performed action '{Action}' on resource '{Resource}' at {Timestamp}",
                username,
                action,
                resource,
                DateTime.UtcNow);

            return Task.CompletedTask;
        }

        public Task LogUnauthorizedAccessAsync(string resource, string reason)
        {
            _logger.LogWarning(
                "[SECURITY] Unauthorized access attempt to resource '{Resource}'. Reason: {Reason} at {Timestamp}",
                resource,
                reason,
                DateTime.UtcNow);

            return Task.CompletedTask;
        }

        public Task LogPasswordChangeAsync(string username)
        {
            _logger.LogInformation(
                "[SECURITY] Password change for user: {Username} at {Timestamp}",
                username,
                DateTime.UtcNow);

            return Task.CompletedTask;
        }
    }
}
