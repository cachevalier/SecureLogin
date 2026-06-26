using Microsoft.Extensions.Logging;

namespace SecureLoginDemo.Logging;

public static class SecurityLoggerExtensions
{
    /// <summary>
    /// Émet un événement de sécurité conforme au vocabulaire OWASP Logging Vocabulary.
    /// Les champs datetime, appid, source_ip, useragent et hostname sont injectés
    /// automatiquement par les enrichers Serilog configurés dans Program.cs.
    /// </summary>
    public static void LogSecurityEvent(
        this ILogger logger,
        string eventName,
        string description,
        LogLevel level,
        params object[] args)
    {
        logger.Log(level, "{Event} " + description, [eventName, ..args]);
    }
}
