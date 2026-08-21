using System.Collections.Generic;
using VRage;

namespace ClientPlugin.Cargo;

public struct CargoLine
{
    public string Name;
    public MyFixedPoint RawAmount;
}

public class CargoSummary
{
    public string GridName;
    public MyFixedPoint TotalMass;
    public MyFixedPoint TotalVolume;

    public readonly List<CargoLine> Ores = new List<CargoLine>();
    public readonly List<CargoLine> Ingots = new List<CargoLine>();
    public readonly List<CargoLine> Components = new List<CargoLine>();
    public readonly List<CargoLine> Ammo = new List<CargoLine>();

    public bool IsEmpty =>
        Ores.Count + Ingots.Count + Components.Count + Ammo.Count == 0 &&
        TotalMass == 0 && TotalVolume == 0;

    public void Clear()
    {
        GridName = null;
        TotalMass = 0;
        TotalVolume = 0;
        Ores.Clear();
        Ingots.Clear();
        Components.Clear();
        Ammo.Clear();
    }
}
