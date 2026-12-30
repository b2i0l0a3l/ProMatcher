using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(AppDbContext context, ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetUserModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new GetUserModel(u.Id, u.Email, u.FirstName, u.LastName, u.PhoneNumber, u.Role, u.IsActive, u.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(User), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(User), id);
            return Errors.Failure(nameof(User), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<GetUserModel>> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Users.AsNoTracking()
                .Where(u => u.Email == email)
                .Select(u => new GetUserModel(u.Id, u.Email, u.FirstName, u.LastName, u.PhoneNumber, u.Role, u.IsActive, u.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(User), nameof(User.Email), email) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with email {Email}", nameof(User), email);
            return Errors.Failure(nameof(User), nameof(GetByEmailAsync));
        }
    }

    public async Task<Result<PagedResult<GetUserModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Users.AsNoTracking()
                .OrderByDescending(u => u.CreatedAt).ThenBy(u=>u.Id)
                .Select(u => new GetUserModel(u.Id, u.Email, u.FirstName, u.LastName, u.PhoneNumber, u.Role, u.IsActive, u.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(User));
            return Errors.Failure(nameof(User), nameof(GetAllAsync));
        }
    }

  

    public async Task<Result<Guid>> AddAsync(CreateUserModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new User
            {
                Id = Guid.NewGuid(),
                Email = model.Email,
                PasswordHash = model.PasswordHash,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.Users.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(User));
            return Errors.Failure(nameof(User), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateUserModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Users.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(User), id);

            entity.FirstName = model.FirstName;
            entity.LastName = model.LastName;
            entity.PhoneNumber = model.PhoneNumber;
            entity.IsActive = model.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(User), id);
            return Errors.Failure(nameof(User), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Users.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(User), id);
            _context.Users.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(User), id);
            return Errors.Failure(nameof(User), nameof(DeleteAsync));
        }
    }
}
