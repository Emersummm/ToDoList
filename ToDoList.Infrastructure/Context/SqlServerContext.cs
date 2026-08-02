using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Context
{
    public class SqlServerContext : DbContext
    {
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<IntegrationClient> IntegrationClient { get; set; }


        public SqlServerContext(DbContextOptions<SqlServerContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ToDo>().ToTable("Todo");

            modelBuilder.Entity<ToDo>().HasKey(x => x.Id);

            modelBuilder.Entity<ToDo>()
                .Property(todo => todo.Status)
                .HasConversion<string>();

            modelBuilder.Entity<ToDo>()
                .Property(todo => todo.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<ToDo>()
                .Property(todo => todo.Title)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<ToDo>()
                .Property(todo => todo.DueDate)
                .IsRequired();
        }
     }
}
