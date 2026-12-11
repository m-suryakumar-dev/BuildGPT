using LearnGPT.Api.Data;
using LearnGPT.Api.DTOs;
using LearnGPT.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Pkcs;

namespace LearnGPT.Api.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponse>> GetAllUsers()
        {
            return await _context.Users
                .AsNoTracking()
                .Where(user => !user.IsDeleted)
                .Select(user => new UserResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }).ToListAsync();
        }

        public async Task<UserResponse?> GetUserResponseById(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(user => user.Id == userId)
                .Select(user => new UserResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                })
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserById(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<int> GetTotalRegularUsers()
        {
            return await _context.Users
                .CountAsync(user => !user.IsDeleted && user.Role == "User");
        }
        public async Task<int> GetTotalUsers()
        {
            return await _context.Users
                .CountAsync(user => !user.IsDeleted);
        }

        public async Task<int> GetTotalAdmins()
        {
            return await _context.Users
                .CountAsync(user => user.Role == "Admin" && !user.IsDeleted);
        }


        public async Task<bool> UpdateUserProfile(
            int userId,
            UpdateUserRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return false;

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var emailExists = await _context.Users.AnyAsync(
                u => u.Email == normalizedEmail && u.Id != userId
            );

            if (emailExists)
                throw new InvalidOperationException(
                    "This email address is already registered.");

            user.Name = request.Name.Trim();
            user.Email = normalizedEmail;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteUserProfile(int userId)
        {

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return false;
            user.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserRecord(int userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
             // we use permanent deletion later.
            return true;
        }

        public async Task<AdminDashboardResponse> GetAdminDashboard()
        {
           return new AdminDashboardResponse
           {
               TotalUsers = await GetTotalUsers(),
               TotalAdmins = await GetTotalAdmins(),
               TotalRegularUsers = await GetTotalRegularUsers()
           };
        }

    }
}