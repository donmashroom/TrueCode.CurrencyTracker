using MediatR;
using TrueCode.UserService.Application.Dtos;
using TrueCode.UserService.Domain.Repositories;

namespace TrueCode.UserService.Application.Queries;

public record GetUserCurrenciesQuery(Guid UserId) : IRequest<Result<UserDto>>;

public class GetUserCurrenciesQueryHandler : IRequestHandler<GetUserCurrenciesQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserCurrenciesQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserCurrenciesQuery request, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, ct);
        if (user == null)
            return Result<UserDto>.Failure("User not found");

        return Result<UserDto>.Success(new UserDto(user.Name, user.FavoriteCurrencies.CurrenciesIds));
    }
}

