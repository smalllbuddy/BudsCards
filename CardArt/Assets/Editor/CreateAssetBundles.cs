using System.IO;
using UnityEditor;
using UnityEngine;

public static class CreateAssetBundles
{
    [MenuItem("Assets/Build BudsCards Art")]
    public static void Build()
    {
        const string bundle = "budscardsart";
        const string output = "Temp/BudsCardsBundles";
        Directory.CreateDirectory(output);
        var manifest = BuildPipeline.BuildAssetBundles(output,
            BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);
        if (manifest == null || !System.Array.Exists(manifest.GetAllAssetBundles(), name => name == bundle))
            throw new IOException("Unity did not build " + bundle);
        var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../AssetsEmbedded"));
        Directory.CreateDirectory(folder);
        var target = Path.Combine(folder, bundle);
        File.Copy(Path.Combine(output, bundle), target, true);
        Debug.Log("Updated " + target);
    }
}
