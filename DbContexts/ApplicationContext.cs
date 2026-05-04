using backend.Models.Clients;
using backend.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace backend.DbContexts
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Interaction> Interactions { get; set; }

        public DbSet<ClientFile> ClientFiles { get; set; }
    }
}