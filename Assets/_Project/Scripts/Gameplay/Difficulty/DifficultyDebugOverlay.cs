#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;

namespace BlockBlast.Difficulty
{
    internal static class DifficultyDebugOverlay
    {
        internal static void Draw(string summary)
        {
            if (string.IsNullOrEmpty(summary)) return;
            float scale = Mathf.Max(1, Screen.width / 540f);
            Rect area = new Rect(8, Screen.height / scale - 120, Mathf.Min(524, Screen.width / scale - 16), 112);
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix *= Matrix4x4.Scale(new Vector3(scale, scale, 1));
            try
            {
                GUI.Box(area, "");
                area.x += 8;
                area.y += 4;
                GUI.Label(area, summary);
            }
            finally
            {
                GUI.matrix = previous;
            }
        }
    }
}
#endif
