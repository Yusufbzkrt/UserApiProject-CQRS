using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApi.Domain.Entities;

namespace UserApi.Infrastructure.Persistence
{
    public class UserApiDbContext : DbContext

    {
        public UserApiDbContext(DbContextOptions<UserApiDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
    }
}
