using System.Security.Cryptography;
using ToDoList.Application.Interfaces;

namespace ToDoList.Infrastructure.Security
{
    public class ApiKeyGenerator : IApiKeyGenerator
    {
        public string Generate()
        {
            return Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32));
        }
    }
}
