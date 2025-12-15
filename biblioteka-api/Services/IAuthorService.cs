using biblioteka_api.DTOs;
using biblioteka_api.Models;

namespace biblioteka_api.Services;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAsync();
    Task<AuthorDto?> GetByIdAsync(int id);
    Task<(OperationResult Result, AuthorDto? Author)> CreateAsync(CreateAuthorDto dto);
    Task<OperationResult> UpdateAsync(int id, UpdateAuthorDto dto);
    Task<OperationResult> DeleteAsync(int id);
}

