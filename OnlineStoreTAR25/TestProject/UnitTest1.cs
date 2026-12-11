using Microsoft.EntityFrameworkCore;
using OnlineStoreTAR25ApplicationServices.Services;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.Serviceinterface;
using ShopTARpe25.Data;

namespace TestProject;

public class UnitTest1
{
    [Fact]
    public async Task AddBookAsync_SavesBookAsAvailable()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();
        var dto = new LibraryDto
        {
            Title = "Uus raamat",
            Author = "Test Autor",
            PublishedYear = 2024
        };

        var added = await fixture.Service.AddBookAsync(dto);
        var saved = await fixture.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == added.Id);

        Assert.Equal("Uus raamat", saved.Title);
        Assert.True(saved.IsAvailable);
    }

    [Fact]
    public async Task GetBooksByYearAsync_ReturnsOnlyBooksFromRequestedYear()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        var books = await fixture.Service.GetBooksByYearAsync(2020);

        Assert.Equal(
            new[] { fixture.BookA.Id, fixture.BookC.Id }.ToHashSet(),
            books.Select(book => book.Id).ToHashSet());
        Assert.DoesNotContain(books, book => book.Id == fixture.BookB.Id);
    }

    [Fact]
    public async Task GetBookByTitleAsync_ReturnsMatchingBookOrNullWhenMissing()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        var found = await fixture.Service.GetBookByTitleAsync("Andmebaaside alused");
        var missing = await fixture.Service.GetBookByTitleAsync("Puuduv pealkiri");

        Assert.Equal(fixture.BookB.Id, found.Id);
        Assert.Null(missing);
    }

    [Fact]
    public async Task GetCurrentlyBorrowedBooksAsync_ExcludesBooksWithReturnedLoans()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();
        fixture.Context.Loans.Add(new Loan
        {
            BookId = fixture.BookA.Id,
            Book = fixture.BookA,
            ReaderId = fixture.ReaderA.Id,
            Reader = fixture.ReaderA,
            LoanDate = DateTime.UtcNow.AddDays(-10),
            ReturnDate = DateTime.UtcNow.AddDays(-2)
        });
        await fixture.Context.SaveChangesAsync();

        var borrowedBooks = await fixture.Service.GetCurrentlyBorrowedBooksAsync();

        Assert.Contains(borrowedBooks, book => book.Id == fixture.BookB.Id);
        Assert.DoesNotContain(borrowedBooks, book => book.Id == fixture.BookA.Id);
    }

    [Fact]
    public async Task UpdateBookTitleAsync_PersistsNewTitle()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        var updated = await fixture.Service.UpdateBookTitleAsync(
            fixture.BookA.Id,
            "Tarkvara testimine - uus pealkiri");
        var saved = await fixture.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == fixture.BookA.Id);

        Assert.Equal("Tarkvara testimine - uus pealkiri", updated.Title);
        Assert.Equal(updated.Title, saved.Title);
    }

    [Fact]
    public async Task ReturnBookAsync_SetsReturnDateAndMakesBookAvailable()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        var returned = await fixture.Service.ReturnBookAsync(fixture.ActiveLoan.Id);
        var loan = await fixture.Context.Loans
            .AsNoTracking()
            .SingleAsync(item => item.Id == fixture.ActiveLoan.Id);
        var book = await fixture.Context.Books
            .AsNoTracking()
            .SingleAsync(item => item.Id == fixture.BookB.Id);

        Assert.True(returned);
        Assert.NotNull(loan.ReturnDate);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public async Task AddReaderAsync_SavesReaderAndMakesItSearchable()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        var added = await fixture.Service.AddReaderAsync(
            "Mari Mets",
            "mari.mets@example.test");
        var found = await fixture.Service.GetReadersAsync("mari.mets@example.test");

        var reader = Assert.Single(found);
        Assert.Equal(added.Id, reader.Id);
        Assert.Equal("Mari Mets", reader.FullName);
    }

    [Fact]
    public async Task DeleteBookAsync_RejectsActiveLoanAndDeletesUnborrowedBook()
    {
        using var fixture = await LibraryTestFixture.CreateAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.Service.DeleteBookAsync(fixture.BookB.Id));
        Assert.True(await fixture.Context.Books.AnyAsync(book => book.Id == fixture.BookB.Id));

        var deleted = await fixture.Service.DeleteBookAsync(fixture.BookC.Id);
        var stillExists = await fixture.Context.Books
            .AnyAsync(book => book.Id == fixture.BookC.Id);

        Assert.True(deleted);
        Assert.False(stillExists);
    }
}

internal sealed class LibraryTestFixture : IDisposable
{
    private LibraryTestFixture(LibraryContext context)
    {
        Context = context;
        Service = new LibraryServices(context, new TestFileServices());
    }

    public LibraryContext Context { get; }
    public ILibraryServices Service { get; }
    public Book BookA { get; private set; } = null!;
    public Book BookB { get; private set; } = null!;
    public Book BookC { get; private set; } = null!;
    public Reader ReaderA { get; private set; } = null!;
    public Loan ActiveLoan { get; private set; } = null!;

    public static async Task<LibraryTestFixture> CreateAsync()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase($"LibraryTests-{Guid.NewGuid()}")
            .Options;
        var fixture = new LibraryTestFixture(new LibraryContext(options));

        fixture.BookA = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Tarkvara testimine",
            Author = "Mari Tamm",
            PublishedYear = 2020,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };
        fixture.BookB = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Andmebaaside alused",
            Author = "Jaan Kask",
            PublishedYear = 2010,
            IsAvailable = false,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };
        fixture.BookC = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Veebirakendused",
            Author = "Liis Saar",
            PublishedYear = 2020,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };
        fixture.ReaderA = new Reader
        {
            FullName = "Kati Kask",
            Email = "kati.kask@example.test"
        };
        fixture.ActiveLoan = new Loan
        {
            BookId = fixture.BookB.Id,
            Book = fixture.BookB,
            Reader = fixture.ReaderA,
            LoanDate = DateTime.UtcNow.AddDays(-3),
            ReturnDate = null
        };
        fixture.Context.AddRange(
            fixture.BookA,
            fixture.BookB,
            fixture.BookC,
            fixture.ReaderA,
            fixture.ActiveLoan);
        await fixture.Context.SaveChangesAsync();

        return fixture;
    }

    public void Dispose() => Context.Dispose();
}

internal sealed class TestFileServices : IFileServices
{
    public void FilesToApi(LibraryDto dto, Book domain)
    {
    }

    public Task<FileToApi> RemoveImageFromApi(FileToApiDto dto) =>
        throw new NotSupportedException();

    public Task<List<FileToApi>> RemoveImagesFromApi(FileToApiDto[] dto) =>
        throw new NotSupportedException();
}
