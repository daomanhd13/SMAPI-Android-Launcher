
using Android.App;
using Android.Content.PM;
using System;
using System.Linq;
using System.IO;

namespace Launcher;

internal static class GameApkTool
{
    public const string GamePlayStorePackageName =
        "com.chucklefish.stardewvalley";

    public const string GameGalaxyStorePackageName =
        "com.chucklefish.stardewvalleysamsung";

    static bool IsGameFromPlayStore = false;
    static bool IsGameFromGalaxyStore = false;

    static PackageInfo _currentPackageInfo;

    public static string GameInstalledFromStoreName =>
        IsGameFromPlayStore ? "Play Store" :
        IsGameFromGalaxyStore ? "Galaxy Store" :
        IsInstalled ? "Sideloaded APK" : "Unknown";

    static GameApkTool()
    {
        Console.WriteLine("Initialize Stardew Apk Tool");

        var playStore =
            ApkTool.GetPackageInfo(GamePlayStorePackageName);

        var samsung =
            ApkTool.GetPackageInfo(GameGalaxyStorePackageName);

        if (samsung != null)
        {
            _currentPackageInfo = samsung;
            IsGameFromGalaxyStore = true;
        }
        else if (playStore != null)
        {
            _currentPackageInfo = playStore;
            IsGameFromPlayStore = true;
        }
        else
        {
            _currentPackageInfo = null;
        }
    }

    public static PackageInfo CurrentPackageInfo =>
        _currentPackageInfo;

    public static bool IsInstalled =>
        CurrentPackageInfo?.ApplicationInfo != null;

    public static Android.Content.Context GetContext =>
        Application.Context;

    public static string? BaseApkPath =>
        CurrentPackageInfo?.ApplicationInfo?.PublicSourceDir;

    public static string? Arm64ApkPath
    {
        get
        {
            try
            {
                if (!IsInstalled)
                    return null;

                var splits =
                    CurrentPackageInfo.ApplicationInfo.SplitSourceDirs;

                // Look for ARM64 split
                var arm64 = splits?
                    .FirstOrDefault(path =>
                        path.Contains("split_config.arm64",
                            StringComparison.OrdinalIgnoreCase));

                // Single APK or universal APK
                return arm64 ?? BaseApkPath;
            }
            catch (Exception ex)
            {
                ErrorDialogTool.Show(ex, "Error getting Arm64ApkPath");
                return null;
            }
        }
    }

    public static string? ContentApkPath
    {
        get
        {
            try
            {
                if (!IsInstalled)
                    return null;

                var splits =
                    CurrentPackageInfo.ApplicationInfo.SplitSourceDirs;

                var content = splits?
                    .FirstOrDefault(path =>
                        path.Contains("split_content",
                            StringComparison.OrdinalIgnoreCase));

                // Single APK fallback
                return content ?? BaseApkPath;
            }
            catch (Exception ex)
            {
                ErrorDialogTool.Show(ex, "Error getting ContentApkPath");
                return null;
            }
        }
    }

    public static Version SupportMinimumGameVersion =>
        new Version(1, 6, 15, 3);

    public static Version CurrentGameVersion
    {
        get
        {
            if (CurrentPackageInfo == null)
                return new Version(0, 0, 0, 0);

            return Version.TryParse(
                CurrentPackageInfo.VersionName,
                out var version)
                ? version
                : new Version(0, 0, 0, 0);
        }
    }

    public static bool IsGameVersionSupport =>
        CurrentGameVersion >= SupportMinimumGameVersion;
}
