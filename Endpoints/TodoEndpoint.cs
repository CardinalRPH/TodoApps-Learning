using Microsoft.EntityFrameworkCore;


public static class TodoEndpoints
{
    public static RouteGroupBuilder MapTodoEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (AppDbContext db) => await db.Todos.ToListAsync());
        group.MapGet("/complete", async (AppDbContext db) => await db.Todos.Where(t => t.IsComplete).ToListAsync());
        group.MapGet("/{id}", async (int id, AppDbContext db) => await db.Todos.FindAsync(id) is Todo todo ? Results.Ok(todo) : Results.NotFound());

        group.MapPost("/", async (Todo todo, AppDbContext db) =>
        {
            var existTodo = await db.Todos.FindAsync(todo.Id);
            if (existTodo is not null)
            {
                return Results.Json(new
                {
                    success = false,
                    message = $"Todo with ID {todo.Id} already exists."
                }, statusCode: 400);
            }
            db.Todos.Add(todo);
            await db.SaveChangesAsync();

            return Results.Json(new
            {
                success = true,
                message = "Todo created successfully.",
                data = todo
            }, statusCode: 201);
        });

        group.MapPut("/{id}", async (int id, Todo inputTodo, AppDbContext db) =>
        {
            var todo = await db.Todos.FindAsync(id);

            if (todo is null)
            {
                return Results.NotFound();
            }

            todo.Name = inputTodo.Name;
            todo.IsComplete = inputTodo.IsComplete;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (int id, AppDbContext db) =>
        {
            if (await db.Todos.FindAsync(id) is Todo todo)
            {
                db.Todos.Remove(todo);
                await db.SaveChangesAsync();
                return Results.NoContent();
            }

            return Results.NotFound();
        });
        return group;
    }
}