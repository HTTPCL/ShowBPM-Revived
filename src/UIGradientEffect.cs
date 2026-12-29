using UnityEngine;
using UnityEngine.UI;

namespace ShowBPMRevived
{
    /// <summary>
    /// 给 Text 网格顶点重新着色的 BaseMeshEffect：支持纯色、双色渐变（水平/垂直）。
    /// 必须添加在 Shadow 之前，这样阴影会以黑色另行生成，不会被渐变染色。
    /// </summary>
    public class UIGradientEffect : BaseMeshEffect
    {
        public Color Color1 = Color.white;
        public Color Color2 = Color.white;
        public bool UseGradient;
        public bool Vertical;

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh == null || vh.currentVertCount == 0)
            {
                return;
            }

            int count = vh.currentVertCount;
            var vertex = new UIVertex();
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minY = float.MaxValue;
            float maxY = float.MinValue;

            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                Vector3 p = vertex.position;
                if (p.x < minX) minX = p.x;
                if (p.x > maxX) maxX = p.x;
                if (p.y < minY) minY = p.y;
                if (p.y > maxY) maxY = p.y;
            }

            float width = maxX - minX;
            float height = maxY - minY;

            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                float t = 0f;
                if (UseGradient)
                {
                    if (Vertical)
                    {
                        // 从上到下：顶点 y 越高越靠近起点色
                        if (height > 1e-4f)
                        {
                            t = Mathf.Clamp01((maxY - vertex.position.y) / height);
                        }
                    }
                    else
                    {
                        // 从左到右
                        if (width > 1e-4f)
                        {
                            t = Mathf.Clamp01((vertex.position.x - minX) / width);
                        }
                    }
                }

                Color c = Color.LerpUnclamped(Color1, Color2, t);
                vertex.color = c;
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}
