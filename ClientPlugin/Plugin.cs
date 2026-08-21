using System.Reflection;
using ClientPlugin.Settings;
using ClientPlugin.Settings.Layouts;
using Sandbox.Graphics.GUI;
using VRage.Plugins;

#if !DEV_BUILD
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
#endif

namespace ClientPlugin;

public class Plugin : IPlugin
{
    public const string Name = "CargoHudOverlay";
    public static Plugin Instance { get; private set; }
    private SettingsGenerator settingsGenerator;

    public void Init(object gameInstance)
    {
        Instance = this;
        settingsGenerator = new SettingsGenerator();
    }

    public void Dispose() => Instance = null;

    public void Update() { }

    public void OpenConfigDialog()
    {
        settingsGenerator.SetLayout<Simple>();
        MyGuiSandbox.AddScreen(settingsGenerator.Dialog);
    }
}
