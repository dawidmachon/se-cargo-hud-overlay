using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using ClientPlugin.Settings;
using ClientPlugin.Settings.Elements;
using Sandbox.Graphics.GUI;
using VRageMath;

namespace ClientPlugin;

public class Config : INotifyPropertyChanged
{
    #region Options

    private bool enabled = true;
    private float anchorX = 0.005f;
    private float anchorY = 0.32f;
    private float textScale = 0.7f;
    private Color textColor = new Color(0xB0 / 255f, 0xE0 / 255f, 0xFF / 255f, 1f);
    private bool showOre = true;
    private bool showIngot = true;
    private bool showComponent = true;
    private bool showAmmo = true;
    private bool showMass = true;
    private bool showVolume = true;
    private float pollHz = 0.5f;
    private int topPerCategory = 5;
    private float minRedrawIntervalMs = 250f;

    #endregion

    #region User interface

    public readonly string Title = "Cargo HUD Overlay";

    [Separator("Master")]
    [Checkbox(description: "Show the cargo overlay on the HUD while seated in a cockpit / remote control / flight seat.")]
    public bool Enabled { get => enabled; set => SetField(ref enabled, value); }

    [Separator("Anchor (normalized GUI coordinates, 0..1)")]
    [Slider(0f, 0.95f, 0.005f, SliderAttribute.SliderType.Float, description: "Horizontal position. 0 = far left, 1 = far right.")]
    public float AnchorX { get => anchorX; set => SetField(ref anchorX, value); }

    [Slider(0f, 0.95f, 0.005f, SliderAttribute.SliderType.Float, description: "Vertical position. 0 = top, 1 = bottom.")]
    public float AnchorY { get => anchorY; set => SetField(ref anchorY, value); }

    [Separator("Text")]
    [Slider(0.4f, 2.5f, 0.05f, SliderAttribute.SliderType.Float, description: "Text scale multiplier.")]
    public float TextScale { get => textScale; set => SetField(ref textScale, value); }

    [Color(hasAlpha: true, description: "Text color (RGBA). Default soft cyan.")]
    public Color TextColor { get => textColor; set => SetField(ref textColor, value); }

    [Separator("Categories")]
    [Checkbox(description: "Show ore totals.")]
    public bool ShowOre { get => showOre; set => SetField(ref showOre, value); }

    [Checkbox(description: "Show ingot totals.")]
    public bool ShowIngot { get => showIngot; set => SetField(ref showIngot, value); }

    [Checkbox(description: "Show component totals.")]
    public bool ShowComponent { get => showComponent; set => SetField(ref showComponent, value); }

    [Checkbox(description: "Show ammunition totals.")]
    public bool ShowAmmo { get => showAmmo; set => SetField(ref showAmmo, value); }

    [Checkbox(description: "Show total cargo mass above the categories.")]
    public bool ShowMass { get => showMass; set => SetField(ref showMass, value); }

    [Checkbox(description: "Show the total cargo volume above the categories.")]
    public bool ShowVolume { get => showVolume; set => SetField(ref showVolume, value); }

    [Separator("Performance")]
    [Slider(0f, 5f, 0.1f, SliderAttribute.SliderType.Float, description: "Fallback polling rate (Hz). 0 = off. The plugin already refreshes on inventory-change events; this is only a safety net.")]
    public float PollHz { get => pollHz; set => SetField(ref pollHz, value); }

    [Slider(0, 20, 1, SliderAttribute.SliderType.Integer, description: "Maximum individual items to show per category before folding into '+ N more'.")]
    public int TopPerCategory { get => topPerCategory; set => SetField(ref topPerCategory, value); }

    [Slider(0f, 2000f, 50f, SliderAttribute.SliderType.Float, description: "Minimum interval between text rebuilds (ms). Smooths out bursts when a refinery refines many items in one tick.")]
    public float MinRedrawIntervalMs { get => minRedrawIntervalMs; set => SetField(ref minRedrawIntervalMs, value); }

    [Button(description: "Reset position to the default anchor (0.005, 0.32).")]
    public void ResetPosition()
    {
        AnchorX = 0.005f;
        AnchorY = 0.32f;
        MyGuiSandbox.AddScreen(MyGuiSandbox.CreateMessageBox(
            MyMessageBoxStyleEnum.Info,
            buttonType: MyMessageBoxButtonsType.OK,
            messageText: new StringBuilder("Position reset to default."),
            messageCaption: new StringBuilder("Cargo HUD Overlay"),
            size: new Vector2(0.4f, 0.2f)));
    }

    #endregion

    #region Property change notification boilerplate

    public static readonly Config Default = new Config();
    public static readonly Config Current = ConfigStorage.Load();

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    #endregion
}
