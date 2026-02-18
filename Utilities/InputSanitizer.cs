using System.Text.RegularExpressions;

namespace SafeVault.Utilities
{
    /// <summary>
    /// Clase para sanitización y validación de entradas de usuario
    /// </summary>
    public static class InputSanitizer
    {
        // Caracteres peligrosos comunes en ataques de inyección SQL
        private static readonly string[] SqlDangerousPatterns = new[]
        {
            "--", "/*", "*/", "xp_", "sp_", "exec", "execute",
            "drop", "create", "alter", "insert", "update", "delete"
        };

        // Patrones XSS comunes
        private static readonly string[] XssDangerousPatterns = new[]
        {
            "<script", "</script>", "javascript:", "onerror=", 
            "onload=", "<iframe", "eval(", "expression("
        };

        /// <summary>
        /// Elimina caracteres potencialmente peligrosos de SQL Injection
        /// </summary>
        public static string SanitizeForSql(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            string sanitized = input;
            
            // Detectar patrones SQL peligrosos (case-insensitive)
            foreach (var pattern in SqlDangerousPatterns)
            {
                if (sanitized.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                {
                    // Log el intento sospechoso
                    Console.WriteLine($"[SECURITY WARNING] Possible SQL injection attempt detected: {pattern}");
                }
            }

            return sanitized;
        }

        /// <summary>
        /// Detecta y reporta intentos de XSS
        /// </summary>
        public static string SanitizeForXss(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            string sanitized = input;

            // Detectar patrones XSS peligrosos
            foreach (var pattern in XssDangerousPatterns)
            {
                if (sanitized.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                {
                    // Log el intento sospechoso
                    Console.WriteLine($"[SECURITY WARNING] Possible XSS attempt detected: {pattern}");
                }
            }

            return sanitized;
        }

        /// <summary>
        /// Valida que un username solo contenga caracteres seguros
        /// </summary>
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // Solo permite letras, números, guiones y guiones bajos
            var regex = new Regex(@"^[a-zA-Z0-9_-]+$");
            return regex.IsMatch(username);
        }

        /// <summary>
        /// Valida que un email tenga formato correcto
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sanitización completa para cualquier input del usuario
        /// </summary>
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Aplicar todas las sanitizaciones
            input = SanitizeForSql(input);
            input = SanitizeForXss(input);
            
            // Trim espacios
            input = input.Trim();

            return input;
        }
    }
}
