using UnityEditor;
using UnityEngine;
using System.Linq;
using System.IO;
using System.Collections;

public class CreateAssetBundles
{
	[MenuItem ("Assets/Build Shader Bundle")]
	static void BuildAllAssetBundles ()
	{
		// Bring up save panel
		string path = EditorUtility.SaveFolderPanel("Save Resource", "**", "Shaders");
		string bundleName = "VertexColorMapEmissive.zRetooled.unity3d";
		var opts = BuildAssetBundleOptions.ForceRebuildAssetBundle;
		BuildTarget[] platforms = { BuildTarget.StandaloneWindows64, BuildTarget.StandaloneOSX, BuildTarget.StandaloneLinux64 };
		string[] platformExts = { "-windows", "-macosx", "-linux" };
        
		Object[] selection = Selection.GetFiltered(typeof(Object), SelectionMode.Assets);
		string[] assetNames = new string[selection.Length];
		for (int i = 0; i < selection.Length; i++)
		{
            string assetPath = AssetDatabase.GetAssetPath(selection[i]);
            string fileName = Path.GetFileName(assetPath); 
			assetNames[i] = "Assets/" + fileName;
		}

		for (var i = 0; i < platforms.Length; ++i)
		{
			AssetBundleBuild[] buildMap = new AssetBundleBuild[1];
    		buildMap[0].assetBundleName = bundleName.Replace(".unity3d", platformExts[i] + ".unity3d");
    		buildMap[0].assetNames = assetNames;
            BuildPipeline.BuildAssetBundles(path, buildMap, opts, platforms[i]);
		}
		Selection.objects = selection;
	}
}