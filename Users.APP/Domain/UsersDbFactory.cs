using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Globalization;

namespace Users.APP.Domain
{
    public class UsersDbFactory : IDesignTimeDbContextFactory<UsersDb>
    {
        const string CONNECTIONSTRING = "data source=MovieUsers.db";

        public UsersDb CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UsersDb>();
            optionsBuilder.UseSqlite(CONNECTIONSTRING);
            return new UsersDb(optionsBuilder.Options);
        }

        public static void SeedDb(UsersDb db)
        {
            using var transaction = db.Database.BeginTransaction();
            if (db.Users.Any() || db.Roles.Any() || db.Statuses.Any())
                return;

            var role = new Role() { Name = "Admin" };
            db.Roles.Add(role);
            role = new Role { Name = "User" };
            db.Roles.Add(role);
            db.SaveChanges();
            db.Statuses.Add(new Status
            {
                Title = "Active",
                Users = new List<User>
                {
                    new User
                    {
                        UserName = "admin",
                        Password = "admin",
                        RegistrationDate = new DateTime(
                            2026, 7, 16, 20, 57, 45),
                        UserRoles = new List<UserRole>
                        {
                            new UserRole { RoleId = db.Roles.Single(
                                r => r.Name == "Admin").Id }
                        }
                    },
                    new User
                    {
                        UserName = "user",
                        Password = "user",
                        RegistrationDate = DateTime.Parse(
                            "07/16/2026 20:58:13", new CultureInfo("en-US")),
                        UserRoles = new List<UserRole>
                        {
                            new UserRole { RoleId = db.Roles.Single(
                                r => r.Name == "User").Id }
                        }
                    }
                }
            });
            db.Statuses.Add(new Status { Title = "Inactive" });
            db.SaveChanges();
            transaction.Commit();
        }
    }
}
