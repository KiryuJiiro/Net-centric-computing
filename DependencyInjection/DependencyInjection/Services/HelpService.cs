using DependencyInjection.Interfaces;
namespace DependencyInjection.Services
{
    public class HelpService:IHelpService
    {
        public string GetHelp()
        {
            return "Help has arrived";
        }
    }
}
