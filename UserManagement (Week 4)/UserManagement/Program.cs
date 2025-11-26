using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;
using UserManagement.Features.Users;
using UserManagement.Persistence;
using UserManagement.Validators;
using UserManagement.Common.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc
    (
        "v1",
        new OpenApiInfo
        {
            Title = "User Management API",
            Version = "v1",
            Description = "API for managing users.",
            Contact = new OpenApiContact
            {
                Name = "API Support",
                Email = "support@example.com",


            }
        });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<UserManagementContext>(options =>
    options.UseSqlite("Data Source=usermanagement.db"));
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<GetAllUsersHandler>();
builder.Services.AddScoped<DeleteUserHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
//
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddScoped<CreateBookHandler>();



var app = builder.Build();

// Ensure the database is created at runtime
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserManagementContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI
        (
            c=>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API V1");
                c.RoutePrefix = string.Empty; // Set Swagger UI at app's root
                c.DisplayRequestDuration();
            }
        );
    
    app.MapOpenApi();
}


app.UseHttpsRedirection();

// Task 4.1: registramos el Middleware de Correlación (siempre antes que los endpoints para interceptar las peticiones)
app.UseMiddleware<CorrelationMiddleware>();


// ENDPOINTS

app.MapPost("/users", async (CreateUserRequest req, CreateUserHandler handler) =>
    await handler.Handle(req));
app.MapGet("/users", async (GetAllUsersHandler handler) =>
    await handler.Handle(new GetAllUserRequest()));
app.MapDelete("/users/{id:guid}", async (Guid id, DeleteUserHandler handler) =>
    await handler.Handle(new DeleteuserRequest(id)));

// Books 
app.MapPost("/books", async (CreateBookProfileRequest request, CreateBookHandler handler) =>
    await handler.Handle(request))
    .WithTags("Books");

app.Run();
