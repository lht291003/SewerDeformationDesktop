namespace SewerDeformationSoftware.Logics.Utils;

public class Miscell
{
    public static Window? TopmostWindow() => (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Windows.LastOrDefault(W => W.IsVisible);

    public static void ForceHighPerformanceGpu()
    {
        if (!OperatingSystem.IsWindows()) return;

        Int32 CountDisplayAdapters()
        {
            String AdapterClassKey = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

            using RegistryKey? OpenAdapters = Registry.LocalMachine.OpenSubKey(AdapterClassKey);

            return OpenAdapters?.GetSubKeyNames().Count(Name => Name.Length == 4 && Name.All(Char.IsAsciiDigit)) ?? 0;
        }

        (String? Exe, String? Name) = (Environment.ProcessPath, Assembly.GetEntryAssembly()?.GetName().Name);

        if (!String.IsNullOrEmpty(Exe) && Path.GetFileNameWithoutExtension(Exe).Equals(Name, StringComparison.OrdinalIgnoreCase))
        {
            if (CountDisplayAdapters() >= 2)
            {
                using RegistryKey? SubKey = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences");

                SubKey?.SetValue(Exe, "GpuPreference=2;");
            }
        }
    }
}