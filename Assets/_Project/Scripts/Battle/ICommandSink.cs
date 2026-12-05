using SectorLab.Objectives;
using UnityEngine;

namespace SectorLab.Battle
{
    // Where a device's orders go: straight into the local authority, or over the network to a host.
    public interface ICommandSink
    {
        int RelayIndexOf(RelayPoint relay);
        // Queued is a transport result. Only the authority can return Accepted.
        CommandResult Submit(in UnitCommand command, out Vector3 destination);
    }
}
