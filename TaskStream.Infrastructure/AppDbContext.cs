using Microsoft.EntityFrameworkCore;
using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Repository;

namespace TaskStream.Infrastructure
{
    public class AppDbContext: DbContext
    {
        public DbSet<TaskDTO> Tasks { get; set; }
        public DbSet<ColumnsDataDTO> Columns { get; set; }
        public DbSet<UserDTO> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}