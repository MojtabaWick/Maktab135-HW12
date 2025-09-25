using HW12.Entities;
using HW12.Enums;
using HW12.Infrastructure.DataAccess.Repositories;
using HW12.Interfaces;

namespace HW12.Infrastructure.DataAccess
{
    public static class InMemoryDB
    {
        static IUserRepository _uRepo = new UserRepository();
        public static User? CurrentUser = null;

        public static void Seed()
        {
            var Admin = new User("Manager", "Admin", "Admin", "Admin" );
            Admin.SetRole( Role.Admin );
           _uRepo.Add( Admin );

        }

    }
}
