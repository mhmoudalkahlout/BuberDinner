using System.Net;

namespace BuberDinner.Application.Common.Errors
{
    public class InvalidEmailOrPasswordException : Exception, IServiceException
    {
        public HttpStatusCode StatusCode => HttpStatusCode.Unauthorized;
        public override string Message => "Invalid email or password.";
    }
}
