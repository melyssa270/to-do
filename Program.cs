using Microsoft.EntityFrameworkCore;
using MinimalToDoApi.Data;
using MinimalToDoApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ToDoDbContext>(opt =>
    opt.UseInMemoryDatabase("ToDoList"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/todoitems", async (ToDoDbContext db) =>
    await db.ToDoItems.ToListAsync());

app.MapGet("/todoitems/{id}", async (long id, ToDoDbContext db) =>
    await db.ToDoItems.FindAsync(id)
        is ToDoItem todo
            ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/todoitems", async (ToDoItem todoItem, ToDoDbContext db) =>
{
    db.ToDoItems.Add(todoItem);
    await db.SaveChangesAsync();

    return Results.Created($"/todoitems/{todoItem.Id}", todoItem);
});

app.MapPut("/todoitems/{id}", async (long id, ToDoItem inputTodo, ToDoDbContext db) =>
{
    var todo = await db.ToDoItems.FindAsync(id);

    if (todo is null) return Results.NotFound();

    todo.Name = inputTodo.Name;
    todo.IsComplete = inputTodo.IsComplete;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/todoitems/{id}", async (long id, ToDoDbContext db) =>
{
    if (await db.ToDoItems.FindAsync(id) is ToDoItem todo)
    {
        db.ToDoItems.Remove(todo);
        await db.SaveChangesAsync();
        return Results.Ok(todo);
    }
    return Results.NotFound();

});

app.Run();