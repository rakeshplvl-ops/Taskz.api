using Microsoft.EntityFrameworkCore;
using Taskz.api.Models;

namespace Taskz.api.Data
{
    public class DataService(DbContextOptions<DataService> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<TaskWork> Tasks => Set<TaskWork>();
    }
}
