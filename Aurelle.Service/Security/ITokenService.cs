using Aurelle.Model.Entities;

namespace Aurelle.Service.Security;

public interface ITokenService
{
    string GenerateToken(User user);
}
