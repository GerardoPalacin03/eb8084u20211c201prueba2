using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Acl;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.Acl;

/// <summary>Anti-corruption layer facade of the Substations context.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class SubstationsContextFacade(IDistributionFeederRepository feederRepository) : ISubstationsContextFacade
{
    /// <inheritdoc />
    public async Task<string?> FetchGridReadinessByFeederIdAsync(int feederId, CancellationToken cancellationToken)
    {
        var feeder = await feederRepository.FindByIdAsync(feederId, cancellationToken);
        return feeder?.GridReadiness.ToString();
    }

    /// <inheritdoc />
    public async Task<bool> IsFeederAvailableForDispatchAsync(int feederId, CancellationToken cancellationToken)
    {
        var feeder = await feederRepository.FindByIdAsync(feederId, cancellationToken);
        return feeder?.IsAvailableForDispatch() ?? false;
    }
}
