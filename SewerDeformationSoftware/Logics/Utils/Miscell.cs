namespace SewerDeformationSoftware.Logics.Utils;

public partial class Miscell
{
    public static void ForceHighPerformanceGpu()
    {
        if (!OperatingSystem.IsWindows()) return;

        Int32 CountAdapters()
        {
            String AdapterClassKey = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

            using RegistryKey? OpenAdapters = Registry.LocalMachine.OpenSubKey(AdapterClassKey);

            return OpenAdapters?.GetSubKeyNames().Count(Name => Name.Length == 4 && Name.All(Char.IsAsciiDigit)) ?? 0;
        }

        (String PreferencesKey, String Value) = (@"Software\Microsoft\DirectX\UserGpuPreferences", "GpuPreference=2;");

        (String? ExePath, String? AppAsmName) = (Environment.ProcessPath, Assembly.GetEntryAssembly()?.GetName().Name);

        using RegistryKey HKeyCurrentUser = Registry.CurrentUser;

        Boolean HasSubKey()
        {
            using RegistryKey? SubKey = HKeyCurrentUser.OpenSubKey(PreferencesKey);

            String? Current = SubKey?.GetValue(ExePath) as String;

            if (String.Equals(Current, Value, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        if (!String.IsNullOrEmpty(ExePath) && Path.GetFileNameWithoutExtension(ExePath).Equals(AppAsmName, StringComparison.OrdinalIgnoreCase) && !HasSubKey() && CountAdapters() >= 2)
        {
            using RegistryKey? SubKey = HKeyCurrentUser.CreateSubKey(PreferencesKey);

            SubKey?.SetValue(ExePath, Value);
        }
    }

    public static Window? TopmostWindow() => (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Windows.LastOrDefault(Window => Window.IsVisible);

    public static Boolean IsFileLocked(String FilePath)
    {
        if (File.Exists(FilePath))
        {
            if (OperatingSystem.IsWindows())
            {
                IntPtr CreateFileHandle = CreateFile(FilePath, 0xC0000000, 0, IntPtr.Zero, 3, 0, IntPtr.Zero);

                IntPtr Value = new(-1);

                if (CreateFileHandle == Value)
                {
                    return true;
                }

                CloseHandle(CreateFileHandle);

                return false;
            }
            else
            {

            }
        }

        return false;
    }

    [LibraryImport("Kernel32.dll", EntryPoint = "CreateFileW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr CreateFile(String FN,
                                             UInt32 DA,
                                             UInt32 SM,
                                             IntPtr SA,
                                             UInt32 CD,
                                             UInt32 FAA, IntPtr TF);

    [LibraryImport("Kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial Boolean CloseHandle(IntPtr HandleObject);
}