using Microsoft.EntityFrameworkCore;
using biblioteka_api.Data;
using biblioteka_api.DTOs;
using biblioteka_api.Models;

namespace biblioteka_api.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;

    public BookService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync(int? authorId = null)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        var books = await query
            .OrderBy(b => b.Title)
            .ToListAsync();

        return books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Year = b.Year,
            Author = new AuthorDto
            {
                Id = b.Author.Id,
                FirstName = b.Author.FirstName,
                LastName = b.Author.LastName
            }
        });
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return null;

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDto
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            }
        };
    }

    public async Task<(OperationResult Result, BookDto? Book)> CreateAsync(CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return (OperationResult.ValidationError, null);
        }

        if (dto.Year < 0)
        {
            return (OperationResult.ValidationError, null);
        }

        // Validate authorId (must be positive)
        if (dto.AuthorId <= 0)
        {
            return (OperationResult.ValidationError, null);
        }

        // Verify author exists
        var author = await _context.Authors.FindAsync(dto.AuthorId);
        if (author == null)
        {
            return (OperationResult.ValidationError, null);
        }

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Year = dto.Year,
            AuthorId = dto.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Reload with author
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();

        var bookDto = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDto
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            }
        };

        return (OperationResult.Success, bookDto);
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return OperationResult.NotFound;

        if (dto.Title != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return OperationResult.ValidationError;
            }
            book.Title = dto.Title.Trim();
        }

        if (dto.Year.HasValue)
        {
            if (dto.Year.Value < 0)
            {
                return OperationResult.ValidationError;
            }
            book.Year = dto.Year.Value;
        }

        if (dto.AuthorId.HasValue)
        {
            // Validate authorId first (must be positive)
            if (dto.AuthorId.Value <= 0)
            {
                return OperationResult.ValidationError;
            }
            
            // Verify author exists
            var author = await _context.Authors.FindAsync(dto.AuthorId.Value);
            if (author == null)
            {
                return OperationResult.ValidationError;
            }
            book.AuthorId = dto.AuthorId.Value;
        }

        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Copies)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return OperationResult.NotFound;

        // Check if book has copies
        if (book.Copies.Any())
        {
            return OperationResult.ValidationError; // Cannot delete book with copies
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return OperationResult.Success;
    }
}

