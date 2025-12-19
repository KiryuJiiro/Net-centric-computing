using LooselyCoupled.Interfaces;
namespace LooselyCoupled.Services
{
    public class NewAlertMessage:IAlertMessage
    {
        public string Alert()
        {
            return "This is new alert message that replaces old one";
        }
    }
}
