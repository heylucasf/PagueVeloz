using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using PV.Application.UseCases.Accounts;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Clients;
using PV.Application.UseCases.Clients.Commands;
using PV.Application.UseCases.TransactionEvents;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Application.UseCases.Transactions;
using PV.Application.UseCases.Transactions.Commands;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;
using PV.Infrastructure.Repositories;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

builder.Services.AddScoped<IClientsRepository, ClientsRepository>();
builder.Services.AddScoped<IAccountsRepository, AccountsRepository>();
builder.Services.AddScoped<ITransactionsRepository, TransactionsRepository>();
builder.Services.AddScoped<ITransactionEventsRepository, TransactionEventsRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<CreateClientUseCase>();
builder.Services.AddScoped<CreateAccountUseCase>();
builder.Services.AddScoped<CreateTransactionUseCase>();
builder.Services.AddScoped<CreateTransactionEventUseCase>();
builder.Services.AddScoped<GetTransactionEventsByTransactionIdUseCase>();
builder.Services.AddScoped<GetClientByDocumentUseCase>();
builder.Services.AddScoped<GetAllClientsUseCase>();
builder.Services.AddScoped<GetAllAccountsByClientIdUseCase>();
builder.Services.AddScoped<GetAccountByIdUseCase>();
builder.Services.AddScoped<UpdateClientUseCase>();
builder.Services.AddScoped<DeleteClientUseCase>();
builder.Services.AddScoped<RestoreClientUseCase>();
builder.Services.AddScoped<UpdateAccountUseCase>();
builder.Services.AddScoped<DeleteAccountUseCase>();
builder.Services.AddScoped<RestoreAccountUseCase>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateClientCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateAccountCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTransactionCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTransactionEventCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateClientCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateAccountCommandValidator>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "PagueVeloz API",
        Version = "v1",
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        var response = new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration,
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                exception = e.Value.Exception?.Message,
                duration = e.Value.Duration
            })
        };
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true })
        );
    }
});

app.Run();
