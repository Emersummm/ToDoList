using System.Security.Cryptography;
using System.Text;
using ToDoList.Application.Interfaces;

namespace ToDoList.Infrastructure.Security
{
    public class Sha256HashService : IHashService
    {
        public string ComputeHash(string value)
        {
            var bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(value));

            return Convert.ToHexString(bytes);
        }
    }
}
