using MediatR;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Repositories;

namespace TrueCode.UserService.Application.Commands;

public record RegisterUserCommand(
    string Name,
    string Password,
    int[] CurrenciesIds) : IRequest;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand>
{
    private readonly IUserRepository _repository;

    public RegisterUserCommandHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByNameAsync(command.Name, cancellationToken);
        if (existing != null)
            throw new Exception("User already exists");

        var user = new User
        {
            Name = command.Name,
            Password = command.Password,
            FavoriteCurrencies = new UserFavoriteCurrencies
            {
                CurrenciesIds = command.CurrenciesIds
            }
        };

        await _repository.AddAsync(user, cancellationToken);
    }
}