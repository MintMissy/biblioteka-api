using biblioteka_api.DTOs;

namespace biblioteka_api.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync(int? authorId = null);
    Task<BookDto?> GetByIdAsync(int id);
    Task<(OperationResult Result, BookDto? Book)> CreateAsync(CreateBookDto dto);
    Task<OperationResult> UpdateAsync(int id, UpdateBookDto dto);
    Task<OperationResult> DeleteAsync(int id);
}

