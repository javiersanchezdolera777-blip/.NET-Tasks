using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UserManagement.Features.Books;
using UserManagement.Features.Users;
using UserManagement.Middleware;  // Custom exception handling of 10to12 document
using UserManagement.Persistence;
using UserManagement.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddDbContext<UserManagementContext>(options =>
    options.UseSqlite("Data Source=usermanagement.db"));
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<GetAllUsersHandler>();
builder.Services.AddScoped<DeleteUserHandler>();
builder.Services.AddScoped<GetAllBooksHandler>();
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<GetBookByIdHandler>();
builder.Services.AddScoped<DeleteBookHandler>();
builder.Services.AddScoped<UpdateBookHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();


var app = builder.Build();

// exception handling (10to12 document)
app.UseExceptionHandler();


// Ensure the database is created at runtime
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserManagementContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

// -- Endpoints de Users --

app.MapPost("/users", async (CreateUserRequest req, CreateUserHandler handler) => 
        await handler.Handle(req))
    .WithTags("Users");
app.MapGet("/users", async (GetAllUsersHandler handler) =>
    await handler.Handle(new GetAllUserRequest()))
    .WithTags("Users");
app.MapDelete("/users/{id:guid}", async (Guid id, DeleteUserHandler handler) =>
    await handler.Handle(new DeleteUserRequest(id)))
    .WithTags("Users");


// --- Endpoints de Books ---

app.MapPost("/books", async (CreateBookRequest req, CreateBookHandler handler) =>
    await handler.Handle(req))
    .WithTags("Books");
app.MapPut("/books/{id:int}", async (int id, UpdateBookRequest request, UpdateBookHandler handler) =>
    await handler.Handle(id, request))
    .WithTags("Books");

// Page y PageSize from 8to10 document
app.MapGet("/books", async (GetAllBooksHandler handler, int page = 1, int pageSize = 10, string? author = null, string? sortBy = null) =>
{
    int p = (page <= 0) ? 1 : page;
    int ps = (pageSize <= 0) ? 10 : pageSize;
    return await handler.Handle(new GetAllBooksRequest(p, ps, author, sortBy));
})
.WithTags("Books");
app.MapGet("/books/{id:int}", async (int id, GetBookByIdHandler handler) =>
    await handler.Handle(new GetBookByIdRequest(id)))
    .WithTags("Books");
app.MapDelete("/books/{id:int}", async (int id, DeleteBookHandler handler) =>
    await handler.Handle(new DeleteBookRequest(id)))
    .WithTags("Books");


app.Run();





