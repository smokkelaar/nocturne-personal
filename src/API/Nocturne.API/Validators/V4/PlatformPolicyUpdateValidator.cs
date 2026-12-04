using FluentValidation;
using Nocturne.Core.Models.Identity;

namespace Nocturne.API.Validators.V4;

/// <summary>
/// Validates that <see cref="PlatformPolicyUpdate.PeerPolicy"/> is a defined enum value.
/// </summary>
public class PlatformPolicyUpdateValidator : AbstractValidator<PlatformPolicyUpdate>
{
    public PlatformPolicyUpdateValidator()
    {
        RuleFor(x => x.PeerPolicy).IsInEnum();
    }
}
