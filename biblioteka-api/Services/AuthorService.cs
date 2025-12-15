using Microsoft.EntityFrameworkCore;
using biblioteka_api.Data;
using biblioteka_api.DTOs;
using biblioteka_api.Models;

namespace biblioteka_api.Services;

public class AuthorService : IAuthorService
{
    private readonly ApplicationDbContext _context;

    public AuthorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAsync()
    {
        var authors = await _context.Authors
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync();

        return authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName
        });
    }

    public async Task<AuthorDto?> GetByIdAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return null;

        return new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
    }

    public async Task<(OperationResult Result, AuthorDto? Author)> CreateAsync(CreateAuthorDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
        {
            return (OperationResult.ValidationError, null);
        }

        var author = new Author
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim()
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        var authorDto = new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };

        return (OperationResult.Success, authorDto);
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return OperationResult.NotFound;

        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
        {
            return OperationResult.ValidationError;
        }

        author.FirstName = dto.FirstName.Trim();
        author.LastName = dto.LastName.Trim();

        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null)
            return OperationResult.NotFound;

        // Check if author has books
        if (author.Books.Any())
        {
            return OperationResult.ValidationError; // Cannot delete author with books
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }
}

