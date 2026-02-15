using MediatR;
using TrueCode.UserService.Application.Abstractions;
using TrueCode.UserService.Domain.Repositories;

namespace TrueCode.UserService.Application.Commands;

public record LoginUserCommand(
    string Name,
    string Password
) : IRequest<Result<string>>;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<string>>
{
    private readonly IUserRepository _repository;
    private readonly IJwtProvider _jwtProvider;

    public LoginUserCommandHandler(
        IUserRepository repository,
        IJwtProvider jwtProvider)
    {
        _repository = repository;
        _jwtProvider = jwtProvider;
    }

    public async Task<Result<string>> Handle(
        LoginUserCommand request,
        CancellationToken ct)
    {
        var user = await _repository
            .GetByNameAsync(request.Name, ct);

        if (user == null || string.IsNullOrEmpty(user.Name) || user.Password != request.Password)
        {
            return Result<string>.Failure("Invalid credentials");
        }

        var token = _jwtProvider.Generate(user);

        return Result<string>.Success(token);
    }
}