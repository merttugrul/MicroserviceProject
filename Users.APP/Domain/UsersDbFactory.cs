using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Users.APP.Domain
{
    /// <summary>
    /// Factory class for creating instances of <see cref="UsersDb"/> at design time.
    /// This is used by Entity Framework Core tools (e.g., for migrations) when the application is not running.
    /// Implements <see cref="IDesignTimeDbContextFactory{TContext}"/> to provide a way to instantiate the DbContext
    /// with a connection string that EF Core tools can use during design-time operations like Add-Migration or Update-Database.
    /// </summary>
    public class UsersDbFactory : IDesignTimeDbContextFactory<UsersDb>
    {
        /// <summary>
        /// Creates a new instance of <see cref="UsersDb"/> for design-time operations.
        /// This method is called by EF Core tools to obtain a DbContext instance.
        /// </summary>
        /// <param name="args">Command-line arguments passed to the EF Core tools (typically not used).</param>
        /// <returns>A configured instance of <see cref="UsersDb"/> with the specified connection string.</returns>
        public UsersDb CreateDbContext(string[] args)
        {
            // Create a new DbContextOptionsBuilder for UsersDb.
            var optionsBuilder = new DbContextOptionsBuilder<UsersDb>();

            // Configure the DbContext to use SQLite with a specific connection string.
            // The connection string "data source=UsersDB.db" specifies the SQLite database file name.
            // This file will be created in the same directory as the application if it doesn't exist.
            optionsBuilder.UseSqlite("data source=UsersDB.db");

            // Return a new instance of UsersDb with the configured options.
            return new UsersDb(optionsBuilder.Options);
        }
    }
}

