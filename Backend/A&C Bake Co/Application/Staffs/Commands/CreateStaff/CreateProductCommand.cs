using Application.Staffs.DTOs;
using Domain.Enums;

namespace Application.Staffs.Commands.CreateStaff
{
    public sealed record CreateStaffCommand(
        string Username,
        string Password,
        string LastName,
        string FirstName,
        string Role
        ) : IRequest<StaffResponse>;

    public sealed class CreateStaffCommandValidator : AbstractValidator<CreateStaffCommand>
    {
        public CreateStaffCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .WithMessage("Username is required.")
                .MaximumLength(255)
                .WithMessage("Username must not exceed 255 characters");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .MaximumLength(255)
                .WithMessage("Password must not exceed 255 characters")
                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last name is required")
                .MaximumLength(100)
                .WithMessage("Last name should not exceed 100 characters");

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First name is required")
                .MaximumLength(100)
                .WithMessage("First name must not exceed 100 characters");
        }
    }

    internal sealed class CreateStaffCommandHandler(IApplicationDbContext db, IPasswordHasher passwordHasher) : IRequestHandler<CreateStaffCommand, StaffResponse>
    {
        public async Task<StaffResponse> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
        {
            if(!Enum.TryParse<UserRole>(
                request.Role,
                ignoreCase: true,
                out var role
                ) || !Enum.IsDefined(role))
            {
                throw new BusinessRuleException("The specified user role is not supported");
            }

            string userName = request.Username.Trim().ToLowerInvariant();

            if (await db.Staffs.AnyAsync(s => s.Username == userName, cancellationToken))
                throw new BusinessRuleException("Username is already taken");

            string hashedPassword = passwordHasher.Hash(request.Password);

            Staff newStaff = new Staff(
                request.Username,
                hashedPassword,
                request.LastName,
                request.FirstName,
                role
                );

            db.Staffs.Add(newStaff);
            await db.SaveChangesAsync(cancellationToken);

            return StaffResponse.ToResponse(newStaff);
        }
    }
}
