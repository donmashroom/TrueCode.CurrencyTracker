using TrueCode.UserService.Domain.Entities;

namespace TrueCode.UserService.Application.Abstractions;

public interface IJwtProvider
{
    string Generate(User user);
}