using MediatR;

namespace GoGreen.Users.Core.UseCases;

public record CreateUser: IRequest<Guid>
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
}

internal class CreateUserHandler : IRequestHandler<CreateUser, Guid>
{
    public Task<Guid> Handle(CreateUser request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Guid.Empty); // 000-0000-000000000-0000
    }
}