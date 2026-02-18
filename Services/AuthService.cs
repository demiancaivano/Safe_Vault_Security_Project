using SafeVault.Data;
using SafeVault.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace SafeVault.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(string username, string email, string password, string role = "user");
        Task<User?> LoginAsync(string username, string password);
        Task<bool> UserExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Registra un nuevo usuario con hash seguro de contraseña usando BCrypt
        /// </summary>
        public async Task<User?> RegisterAsync(string username, string email, string password, string role = "user")
        {
            // Verificar si el usuario o email ya existe
            if (await UserExistsAsync(username))
            {
                return null; // Usuario ya existe
            }

            if (await EmailExistsAsync(email))
            {
                return null; // Email ya existe
            }

            // Validar que el rol sea válido
            if (role != "user" && role != "admin")
            {
                role = "user"; // Rol por defecto si no es válido
            }

            // Crear hash de la contraseña usando BCrypt con factor de trabajo 12
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <summary>
        /// Autentica un usuario verificando su contraseña con BCrypt
        /// </summary>
        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return null; // Usuario no encontrado
            }

            // Verificar la contraseña usando BCrypt
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return null; // Contraseña incorrecta
            }

            return user;
        }

        /// <summary>
        /// Verifica si un nombre de usuario ya existe
        /// </summary>
        public async Task<bool> UserExistsAsync(string username)
        {
            return await _context.Users
                .AnyAsync(u => u.Username == username);
        }

        /// <summary>
        /// Verifica si un email ya existe
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }
    }
}
