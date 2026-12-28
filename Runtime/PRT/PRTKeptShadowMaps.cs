using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Illusion.Rendering.PRTGI
{
    /// <summary>
    /// Asks URP for the shadow maps it has kept from earlier frames, for lights the camera doesn't see right now.
    /// Stock URP draws every shadow map afresh each frame and keeps none. A URP that caches them (King in Yellow's
    /// does, in its Runtime/KIY/ShadowCache) offers a lookup, which is found here by name so that this package builds
    /// against either.
    /// </summary>
    internal static class PRTKeptShadowMaps
    {
        internal const int MostMapsPerLight = 6;

        const string k_LookupType = "UnityEngine.Rendering.Universal.CachedAdditionalLightShadows, Unity.RenderPipelines.Universal.Runtime";
        const string k_LookupMethod = "GetMaps";

        delegate int GetMaps(ContextContainer frameData, Light light, Matrix4x4[] worldToShadow, Matrix4x4[] projection, RectInt[] squares);

        // Null when this URP keeps no shadow maps.
        static readonly GetMaps s_GetMaps = FindLookup();

        /// <summary>
        /// Fills in the light's kept shadow maps: per map the matrix from world space to its place in the frame's
        /// additional lights shadow texture, its projection matrix and its square in that texture in pixels. The
        /// arrays need <see cref="MostMapsPerLight"/> entries. Returns the number of maps, 0 when there are none.
        /// </summary>
        internal static int Get(ContextContainer frameData, Light light, Matrix4x4[] worldToShadow, Matrix4x4[] projection, RectInt[] squares)
        {
            return s_GetMaps != null ? s_GetMaps(frameData, light, worldToShadow, projection, squares) : 0;
        }

        static GetMaps FindLookup()
        {
            var method = Type.GetType(k_LookupType)?.GetMethod(k_LookupMethod);
            return method != null ? (GetMaps)Delegate.CreateDelegate(typeof(GetMaps), method, throwOnBindFailure: false) : null;
        }
    }
}
