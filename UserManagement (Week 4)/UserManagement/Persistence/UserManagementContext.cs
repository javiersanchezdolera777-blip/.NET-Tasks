using Microsoft.EntityFrameworkCore;
using UserManagement.Features.Users;
using UserManagement.Features.Books;

namespace UserManagement.Persistence;

public class UserManagementContext(DbContextOptions<UserManagementContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
}