using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

public static class UserEndpoint
{
    public static RouteGroupBuilder MapUserEndpoint(this RouteGroupBuilder  group)
    {
        // REGISTER
        group.MapPost("/register", async (AppDbContext db, User user) =>
        {
            // Check duplicate
            if (await db.Users.AnyAsync(x => x.Email == user.Email))
                return Results.BadRequest("Email already exists");

            // Hash password
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Created($"/users/{user.Id}", new { user.Id, user.Email, user.Username });
        });

        // LOGIN
        group.MapPost("/login", async (AppDbContext db, LoginDto req, IConfiguration config) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == req.Email);
            if (user is null) return Results.BadRequest("Invalid email/password");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
                return Results.BadRequest("Invalid email/password");

            var token = JwtToken.Generate(
                user.Id,
                user.Email,
                config["Jwt:Key"]!,
                config["Jwt:Issuer"]!
            );

            return Results.Ok(new { token });
        });

        // GET ALL – hide password
        group.MapGet("/", async (AppDbContext db) =>
            await db.Users
                .Select(u => new { u.Id, u.Name, u.Email, u.Username })
                .ToListAsync()
        );

        // GET BY ID – hide password
        group.MapGet("/{id}", async (int id, AppDbContext db) =>
        {
            var user = await db.Users
                .Where(x => x.Id == id)
                .Select(u => new { u.Id, u.Name, u.Email, u.Username })
                .FirstOrDefaultAsync();

            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        // EDIT USER (need login)
        group.MapPut("/{id}", [Authorize] async (int id, AppDbContext db, UserEditDto data) =>
        {
            var user = await db.Users.FindAsync(id);
            if (user is null) return Results.NotFound();

            user.Name = data.Name ?? user.Name;
            user.Email = data.Email ?? user.Email;
            user.Username = data.Username ?? user.Username;

            await db.SaveChangesAsync();
            return Results.Ok("Updated");
        });

        return group;
    }
}
