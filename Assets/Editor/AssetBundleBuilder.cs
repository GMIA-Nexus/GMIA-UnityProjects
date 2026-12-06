using UnityEditor;
using System.IO;

public class AssetBundleBuilder : Editor
{
    [MenuItem("Tools/Build/iOS AssetBundles")]
    public static void BuildIOS()
    {
        string outputPath = "AssetBundles/iOS";

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            BuildTarget.iOS
        );
    }
    [MenuItem("Tools/Build/Windows AssetBundles")]
    public static void BuildWindows()
    {
        string outputPath = "AssetBundles/Windows";

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows
        );
    }
    [MenuItem("Tools/Build/Android AssetBundles")]
    public static void BuildAndroid()
    {
        string outputPath = "AssetBundles/Android";

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            BuildTarget.Android
        );
    }
}