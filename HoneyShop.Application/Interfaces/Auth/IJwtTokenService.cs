using HoneyShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Application.Interfaces.Auth
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user);
    }
}
