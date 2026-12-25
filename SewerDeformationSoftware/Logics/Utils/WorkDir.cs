namespace SewerDeformationSoftware.Logics.Utils;

public class WorkDir
{
    public static String Warehouse { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Assembly.GetExecutingAssembly().GetName().Name!, $"{Guid.NewGuid():N}".ToUpperInvariant());

    public static void ClearSpace(String FolderPath)
    {
        Directory.EnumerateDirectories(FolderPath).ToList().ForEach(SDPath => ClearSpace(SDPath));

        Directory.EnumerateFiles(FolderPath).ToList().ForEach(SubFilePath =>
        {
            if (!Miscell.IsFileLocked(SubFilePath)) File.Delete(SubFilePath);
        });

        if (!Directory.EnumerateFileSystemEntries(FolderPath).Any()) Directory.Delete(FolderPath);
    }

    public static void CleanupSpaceAfterClosed(String FolderPath)
    {
        String GetLFPath = LockFileNameAsFolder(FolderPath);

        Keep?.Dispose();

        File.SetAttributes(GetLFPath, FileAttributes.None);

        File.Delete(GetLFPath);

        ClearSpace(FolderPath);
    }

    public static void PrepareSpaceAfterLoaded(String FolderPath)
    {
        if (Directory.Exists(FolderPath)) ClearSpace(FolderPath);

        Directory.CreateDirectory(FolderPath);

        String GetLockFilePath = LockFileNameAsFolder(FolderPath);

        Keep = new(GetLockFilePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);

        File.SetAttributes(GetLockFilePath, FileAttributes.ReadOnly | FileAttributes.Hidden);
    }

    public static String LockFileNameAsFolder(String FolderPath)
    {
        String LockName = $"{Path.GetFileName(FolderPath)}.Lock";

        String LockFilePath = Path.Combine(FolderPath, LockName);

        return LockFilePath;
    }

    static FileStream? Keep;
}