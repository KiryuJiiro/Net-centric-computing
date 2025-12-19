using DependencyInjection.Interfaces;
using System;

namespace DependencyInjection.Services
{
    public class SMSService : ISMSService
    {
        public string Sendsms()
        {
            return "This is a SMS message";
        }
    }
}
