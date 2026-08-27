using System.Collections.Generic;
using Sandbox.Game.Entities;
using Sandbox.Game.World;
using Sandbox.ModAPI.Ingame;
using VRage;
using VRage.Game;
using VRage.Game.Entity;
using VRage.Game.ObjectBuilders;
using VRage.Utils;

namespace ClientPlugin.Cargo;

public static class CargoAggregator
{
    private static readonly MyDefinitionId IdOre = new MyDefinitionId(typeof(MyObjectBuilder_Ore), MyStringHash.NullOrEmpty);
    private static readonly MyDefinitionId IdIngot = new MyDefinitionId(typeof(MyObjectBuilder_Ingot), MyStringHash.NullOrEmpty);
    private static readonly MyDefinitionId IdComponent = new MyDefinitionId(typeof(MyObjectBuilder_Component), MyStringHash.NullOrEmpty);
    private static readonly MyDefinitionId IdAmmoMagazine = new MyDefinitionId(typeof(MyObjectBuilder_AmmoMagazine), MyStringHash.NullOrEmpty);

    public static void Aggregate(MyCubeGrid grid, CargoSummary out_summary)
    {
        out_summary.Clear();
        if (grid == null) return;

        out_summary.GridName = grid.DisplayName ?? grid.Name ?? "Grid";

        var localIdentityId = MySession.Static?.LocalHumanPlayer?.Identity?.IdentityId ?? 0;

        var oreMap = new Dictionary<MyDefinitionId, CargoLine>();
        var ingotMap = new Dictionary<MyDefinitionId, CargoLine>();
        var compMap = new Dictionary<MyDefinitionId, CargoLine>();
        var ammoMap = new Dictionary<MyDefinitionId, CargoLine>();
        var oreOrder = new List<MyDefinitionId>();
        var ingotOrder = new List<MyDefinitionId>();
        var compOrder = new List<MyDefinitionId>();
        var ammoOrder = new List<MyDefinitionId>();

        MyFixedPoint totalMass = 0;
        MyFixedPoint totalVolume = 0;

        foreach (var block in grid.GetFatBlocks())
        {
            if ((block as MyEntity)?.Components?.Get<MyInventoryBase>() is not MyInventoryBase inv) continue;
            if (block is not IMyTerminalBlock terminal) continue;
            if (localIdentityId != 0 && !terminal.HasPlayerAccess(localIdentityId)) continue;

            Accumulate(inv, oreMap, ingotMap, compMap, ammoMap,
                       oreOrder, ingotOrder, compOrder, ammoOrder);
            totalMass += inv.CurrentMass;
            totalVolume += inv.CurrentVolume;
        }

        out_summary.TotalMass = totalMass;
        out_summary.TotalVolume = totalVolume;

        Finalize(oreMap, oreOrder, out_summary.Ores);
        Finalize(ingotMap, ingotOrder, out_summary.Ingots);
        Finalize(compMap, compOrder, out_summary.Components);
        Finalize(ammoMap, ammoOrder, out_summary.Ammo);
    }

    private static void Accumulate(
        MyInventoryBase inv,
        Dictionary<MyDefinitionId, CargoLine> oreMap,
        Dictionary<MyDefinitionId, CargoLine> ingotMap,
        Dictionary<MyDefinitionId, CargoLine> compMap,
        Dictionary<MyDefinitionId, CargoLine> ammoMap,
        List<MyDefinitionId> oreOrder,
        List<MyDefinitionId> ingotOrder,
        List<MyDefinitionId> compOrder,
        List<MyDefinitionId> ammoOrder)
    {
        var items = inv.GetItems();
        if (items == null) return;

        foreach (var item in items)
        {
            if (item.Content == null) continue;
            var defId = item.Content.GetId();
            var type = defId.TypeId;

            Dictionary<MyDefinitionId, CargoLine> target;
            List<MyDefinitionId> order;
            if (type == IdOre.TypeId) { target = oreMap; order = oreOrder; }
            else if (type == IdIngot.TypeId) { target = ingotMap; order = ingotOrder; }
            else if (type == IdComponent.TypeId) { target = compMap; order = compOrder; }
            else if (type == IdAmmoMagazine.TypeId) { target = ammoMap; order = ammoOrder; }
            else continue;

            if (!target.TryGetValue(defId, out var line))
            {
                line = new CargoLine { Name = defId.SubtypeName };
                target[defId] = line;
                order.Add(defId);
            }
            line.RawAmount += item.Amount;
            target[defId] = line;
        }
    }

    private static void Finalize(
        Dictionary<MyDefinitionId, CargoLine> map,
        List<MyDefinitionId> order,
        List<CargoLine> dest)
    {
        dest.Capacity = order.Count;
        for (int i = 0; i < order.Count; i++)
            dest.Add(map[order[i]]);
    }
}
