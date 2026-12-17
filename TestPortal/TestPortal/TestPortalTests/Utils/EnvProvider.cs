using DotNetEnv;
using TestPortal.TestPortalTests.Models.TestModels;

namespace TestPortal.TestPortalTests.Utils
{
    public static class EnvProvider
    {
        static EnvProvider()
        {
            Env.Load();
        }

        public static User User => new User
        {
            Login = Env.GetString("LOGIN"),
            Password = Env.GetString("PASSWORD")
        };
    }
}
