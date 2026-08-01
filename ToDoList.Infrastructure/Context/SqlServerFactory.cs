using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace ToDoList.Infrastructure.Context
{
    public class SqlServerContextFactory : IDesignTimeDbContextFactory<SqlServerContext>
    {
        public SqlServerContext CreateDbContext(string[] args)
        {

            var optionsBuilder = new DbContextOptionsBuilder<SqlServerContext>();

            optionsBuilder.UseSqlServer("Server=sql,1433;Database=ToDoDb;User id=sa;Password=SenhaForte123!;TrustServerCertificate=True;");

            return new SqlServerContext(optionsBuilder.Options);
        }
    }
}
