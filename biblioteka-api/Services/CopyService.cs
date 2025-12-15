using Microsoft.EntityFrameworkCore;
using biblioteka_api.Data;
using biblioteka_api.DTOs;
using biblioteka_api.Models;

namespace biblioteka_api.Services;

public class CopyService : ICopyService
{
    private readonly ApplicationDbContext _context;

    public CopyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CopyDto>> GetAllAsync()
    {
        var copies = await _context.Copies
            .Include(c => c.Book)
                .ThenInclude(b => b.Author)
            .OrderBy(c => c.Id)
            .ToListAsync();

        return copies.Select(c => new CopyDto
        {
            Id = c.Id,
            Book = new BookDto
            {
                Id = c.Book.Id,
                Title = c.Book.Title,
                Year = c.Book.Year,
                Author = new AuthorDto
                {
                    Id = c.Book.Author.Id,
                    FirstName = c.Book.Author.FirstName,
                    LastName = c.Book.Author.LastName
                }
            }
        });
    }

    public async Task<CopyDto?> GetByIdAsync(int id)
    {
        var copy = await _context.Copies
            .Include(c => c.Book)
                .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy == null)
            return null;

        return new CopyDto
        {
            Id = copy.Id,
            Book = new BookDto
            {
                Id = copy.Book.Id,
                Title = copy.Book.Title,
                Year = copy.Book.Year,
                Author = new AuthorDto
                {
                    Id = copy.Book.Author.Id,
                    FirstName = copy.Book.Author.FirstName,
                    LastName = copy.Book.Author.LastName
                }
            }
        };
    }

    public async Task<(OperationResult Result, CopyDto? Copy)> CreateAsync(CreateCopyDto dto)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == dto.BookId);

        if (book == null)
        {
            return (OperationResult.NotFound, null);
        }

        var copy = new Copy
        {
            BookId = dto.BookId
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        await _context.Entry(copy).Reference(c => c.Book).LoadAsync();
        await _context.Entry(copy.Book).Reference(b => b.Author).LoadAsync();

        var copyDto = new CopyDto
        {
            Id = copy.Id,
            Book = new BookDto
            {
                Id = copy.Book.Id,
                Title = copy.Book.Title,
                Year = copy.Book.Year,
                Author = new AuthorDto
                {
                    Id = copy.Book.Author.Id,
                    FirstName = copy.Book.Author.FirstName,
                    LastName = copy.Book.Author.LastName
                }
            }
        };

        return (OperationResult.Success, copyDto);
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateCopyDto dto)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
            return OperationResult.NotFound;

        var book = await _context.Books.FindAsync(dto.BookId);
        if (book == null)
        {
            return OperationResult.NotFound;
        }

        copy.BookId = dto.BookId;
        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
            return OperationResult.NotFound;

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }
}

