using System;
using System.ComponentModel;
using System.Diagnostics;
using ClientPlugin.Cargo;
using Sandbox.Game.Entities;
using Sandbox.Game.Gui;
using Sandbox.Game.World;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.Entity;
using VRage.Utils;

namespace ClientPlugin;

[MySessionComponentDescriptor(MyUpdateOrder.AfterSimulation, Priority = 100)]
public class CargoHudSessionComponent : MySessionComponentBase
{
    private MyCubeGrid _subscribedGrid;
    private readonly CargoSummary _summary = new CargoSummary();
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private long _lastRebuildTicks;
    private bool _dirty = true;
    private bool _configHooked;

    public override void LoadData()
    {
        base.LoadData();
        if (!_configHooked)
        {
            Config.Current.PropertyChanged += OnConfigChanged;
            _configHooked = true;
        }
    }

    protected override void UnloadData()
    {
        UnsubscribeFromGrid();
        if (_configHooked)
        {
            Config.Current.PropertyChanged -= OnConfigChanged;
            _configHooked = false;
        }
        base.UnloadData();
    }

    public override void UpdateAfterSimulation()
    {
        if (MySession.Static == null) return;
        EnsureMembership();

        if (_dirty)
        {
            long now = _stopwatch.ElapsedTicks;
            double msSinceLast = (now - _lastRebuildTicks) * 1000.0 / Stopwatch.Frequency;
            if (msSinceLast >= Config.Current.MinRedrawIntervalMs)
            {
                RebuildSummary();
                _lastRebuildTicks = now;
            }
        }

        if (Config.Current.PollHz > 0f && _subscribedGrid != null)
        {
            double intervalMs = 1000.0 / Config.Current.PollHz;
            long now = _stopwatch.ElapsedTicks;
            if ((now - _lastRebuildTicks) * 1000.0 / Stopwatch.Frequency >= intervalMs)
                _dirty = true;
        }
    }

    public override void Draw()
    {
        if (MySession.Static == null) return;
        if (!Config.Current.Enabled) return;
        if (MyHud.MinimalHud || MyHud.CutsceneHud) return;
        if (_subscribedGrid == null) return;
        if (_summary.IsEmpty) return;

        HudRenderer.Draw(_summary, Config.Current);
    }

    private void EnsureMembership()
    {
        var current = GridResolver.GetActiveLocalGrid();
        if (current == _subscribedGrid) return;

        UnsubscribeFromGrid();
        _subscribedGrid = current;

        if (_subscribedGrid == null)
        {
            _summary.Clear();
            _dirty = true;
            return;
        }

        foreach (var block in _subscribedGrid.GetFatBlocks())
        {
            if (block is MyEntity e)
            {
                var inv = e.Components?.Get<MyInventoryBase>();
                if (inv != null)
                    inv.ContentsChanged += OnInventoryChanged;
            }
        }

        _dirty = true;
    }

    private void UnsubscribeFromGrid()
    {
        if (_subscribedGrid == null) return;
        foreach (var block in _subscribedGrid.GetFatBlocks())
        {
            if (block is MyEntity e)
            {
                var inv = e.Components?.Get<MyInventoryBase>();
                if (inv != null)
                    inv.ContentsChanged -= OnInventoryChanged;
            }
        }
    }

    private void OnInventoryChanged(MyInventoryBase _) => _dirty = true;
    private void OnConfigChanged(object sender, PropertyChangedEventArgs e) => _dirty = true;

    private void RebuildSummary()
    {
        _dirty = false;
        if (_subscribedGrid == null)
        {
            _summary.Clear();
            return;
        }
        try
        {
            CargoAggregator.Aggregate(_subscribedGrid, _summary);
        }
        catch (Exception ex)
        {
            MyLog.Default.Warning($"CargoHudOverlay: aggregate failed: {ex.Message}");
        }
    }
}
