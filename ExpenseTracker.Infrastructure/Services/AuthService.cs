using BCrypt.Net;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Infrastructure.Services;

public static class AuthService
{
    public static string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);
    public static bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}