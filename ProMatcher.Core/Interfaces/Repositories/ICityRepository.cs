using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface ICityRepository
{
    Task<Result<GetCityModel>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<PagedResult<GetCityModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<int>> AddAsync(CreateCityModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(int id, UpdateCityModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
