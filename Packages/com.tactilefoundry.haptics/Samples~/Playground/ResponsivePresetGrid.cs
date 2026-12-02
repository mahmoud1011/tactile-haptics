using UnityEngine;
using UnityEngine.UI;

namespace TactileFoundry.Haptics.Samples
{
    internal sealed class ResponsivePresetGrid : MonoBehaviour
    {
        private void LateUpdate()
        {
            var grid = GetComponent<GridLayoutGroup>();
            float width = ((RectTransform)transform).rect.width;
            grid.cellSize = new Vector2(Mathf.Max(1, (width - grid.spacing.x) / 2), 48);
        }
    }
}
