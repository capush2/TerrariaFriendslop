using UnityEngine;

namespace Assets.Scripts
{
    internal static class LayerMaskExtensions
    {
        public static bool Contains(this LayerMask layerMask, int layer)
        {
            var hitLayerMask = 1 << layer;
            return (hitLayerMask & layerMask) != 0;
        }
    }
}
