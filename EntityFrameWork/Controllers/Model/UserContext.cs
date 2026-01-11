using Microsoft.EntityFrameworkCore;

namespace EntityFrameWork.Controllers.Model
{
    public class UserContext: DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }  
    }
}
