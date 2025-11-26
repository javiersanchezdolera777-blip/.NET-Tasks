using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence;

namespace UserManagement.Features.Users;

public class DeleteUserHandler(UserManagementContext context)
{
    public async Task<IResult> Handle(DeleteuserRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync( u=>u.Id == request.Id);
        if (user == null)
        {
            return Results.NotFound();
        }

        context.Users.Remove(user);
        await context.SaveChangesAsync();
        return Results.NoContent();
    }
}