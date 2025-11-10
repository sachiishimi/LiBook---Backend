using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(LiBook.Startup))]
namespace LiBook
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
