using LooselyCoupled.Interfaces;
namespace LooselyCoupled.Services
{
    public class AlertMessage:IAlertMessage
    {
        public string Alert()
        {
            return "This is an alert message";
        }
    }
}
