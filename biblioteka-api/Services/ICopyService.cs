using biblioteka_api.DTOs;

namespace biblioteka_api.Services;

public interface ICopyService
{
    Task<IEnumerable<CopyDto>> GetAllAsync();
    Task<CopyDto?> GetByIdAsync(int id);
    Task<(OperationResult Result, CopyDto? Copy)> CreateAsync(CreateCopyDto dto);
    Task<OperationResult> UpdateAsync(int id, UpdateCopyDto dto);
    Task<OperationResult> DeleteAsync(int id);
}

