using Microsoft.EntityFrameworkCore;
using SportCalendar.Domain.Entities;

namespace SportCalendar.Data
{
    public sealed class CalendarDbContext : DbContext
    {
        public CalendarDbContext(DbContextOptions<CalendarDbContext> options) : base(options)
        {

        }
        public DbSet<ActivityType> ActivityTypes { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<ExerciseStatus> ExerciseStatuses { get; set; }
    }
    public static class ConnectionExtension
    {
        public static WebApplicationBuilder AddData(this WebApplicationBuilder builder)
        {
            /* services.AddDbContext<UserContext>(options => options.UseSqlServer(
     "Data Source=.\\SQLEXPRESS; Database=UserBase; Persist Security Info=False; MultipleActiveResultSets=True; Trusted_Connection=True;"
     ));*/

            builder.Services.AddDbContext<CalendarDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("Sport")));

            return builder;
        }
    }
}
