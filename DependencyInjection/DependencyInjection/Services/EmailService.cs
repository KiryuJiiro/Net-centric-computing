using DependencyInjection.Interfaces;
using System;
namespace DependencyInjection.Services
{
    public class EmailService:IEmailService
    {
        public string SendMail()
        {
            return "This is a mail";
        }
    }
}
