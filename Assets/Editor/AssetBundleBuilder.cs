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
}