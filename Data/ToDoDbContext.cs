using Microsoft.EntityFrameworkCore;
using MinimalToDoApi.Models;

namespace MinimalToDoApi.Data
{
    public class ToDoDbContext : DbContext
    {
        public ToDoDbContext(DbContextOptions<ToDoDbContext> options)
            : base(options)
        {
        }

        public DbSet<ToDoItem> ToDoItems { get; set; } = null!;
    }
}
