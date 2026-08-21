using Sandbox.Game.Entities;
using Sandbox.Game.World;

namespace ClientPlugin.Cargo;

/// <summary>
/// Returns the local grid of the cube block the player is currently seated in
/// (cockpit, remote control, flight seat, etc.). Returns null on foot, in
/// spectator, or when no session exists.
/// </summary>
public static class GridResolver
{
    public static MyCubeGrid GetActiveLocalGrid()
    {
        if (MySession.Static == null) return null;
        if (MySession.Static.ControlledEntity?.Entity is MyCubeBlock block)
            return block.CubeGrid;
        return null;
    }
}
