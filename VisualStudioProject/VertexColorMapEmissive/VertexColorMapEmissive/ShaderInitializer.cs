using System;
using UnityEngine;
using Kopernicus.Components;

namespace VertexColorMapEmissive
{
        [KSPAddon(KSPAddon.Startup.Instantly, true)]
        public class ShaderInitializer : MonoBehaviour
        {
            void Awake()
            {
#if KSP_RETOOLED
                ShaderLoader.LoadAssetBundle("001_DuckweedUtils/VertexColorMapEmissive/Shaders", "VertexColorMapEmissive.zRetooled");
#else
                ShaderLoader.LoadAssetBundle("001_DuckweedUtils/VertexColorMapEmissive/Shaders", "VertexColorMapEmissive");
#endif
            }
        }
}
