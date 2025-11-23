using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.ValueObjects;
using PV.Infrastructure.Data;
using PV.Infrastructure.Repositories;
using Xunit;

namespace PV.Services.Tests.Integracao;

public class TransactionsRepositoryTests
{
    private readonly DbContextOptions<AppDbContext> _options;

    public TransactionsRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_ShouldAddTransaction()
    {
        using var context = new AppDbContext(_options);
        var repository = new TransactionsRepository(context);
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        await repository.AddAsync(transaction, CancellationToken.None);
        await context.SaveChangesAsync();
        var savedTransaction = await context.Transactions.FirstOrDefaultAsync();
        savedTransaction.Should().NotBeNull();
        savedTransaction!.ReferenceId.Should().Be("REF123");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTransaction_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        var repository = new TransactionsRepository(context);
        var result = await repository.GetByIdAsync(transaction.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Id.Should().Be(transaction.Id);
    }

    [Fact]
    public async Task GetByReferenceIdAsync_ShouldReturnTransaction_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        var repository = new TransactionsRepository(context);
        var result = await repository.GetByReferenceIdAsync("REF123", CancellationToken.None);
        result.Should().NotBeNull();
        result!.ReferenceId.Should().Be("REF123");
    }

    [Fact]
    public async Task GetByAccountIdAsync_ShouldReturnTransactions_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var accountId = Guid.NewGuid();
        context.Transactions.Add(Transaction.Create("REF1", accountId, 1, Money.Create(100, Currency.BRL)));
        context.Transactions.Add(Transaction.Create("REF2", accountId, 1, Money.Create(50, Currency.BRL)));
        context.Transactions.Add(Transaction.Create("REF3", Guid.NewGuid(), 1, Money.Create(200, Currency.BRL)));
        await context.SaveChangesAsync();

        var repository = new TransactionsRepository(context);
        var result = await repository.GetByAccountIdAsync(accountId, CancellationToken.None);
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Update_ShouldUpdateTransaction()
    {
        using var context = new AppDbContext(_options);
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        var repository = new TransactionsRepository(context);
        transaction.MarkAsSuccess();
        repository.Update(transaction);
        await context.SaveChangesAsync();
        var updatedTransaction = await context.Transactions.FindAsync(transaction.Id);
        updatedTransaction!.Status.Should().Be(TransactionStatus.Success);
    }
}
