using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Application.Interfaces.Auth
{
    public interface IPasswordHasher
    {
        (string HashBase64, string SaltBase64) HashPassword(string password);

        bool Verify(string password, string hashBase64, string saltBase64);
    }
}
