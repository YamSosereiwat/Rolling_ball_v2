using UnityEngine;
using UnityEngine.UI;

public sealed class MatteGradientScrim : MaskableGraphic
{
    [SerializeField] private Color centerColor = new Color(0.025f, 0.028f, 0.04f, 0.08f);
    [SerializeField] private Color edgeColor = new Color(0.008f, 0.009f, 0.014f, 0.18f);
    [SerializeField] private Color lowerEdgeColor = new Color(0.035f, 0.014f, 0.009f, 0.14f);
    [SerializeField, Range(1, 16)] private int subdivisions = 8;

    protected override void OnPopulateMesh(VertexHelper vertexHelper)
    {
        vertexHelper.Clear();
        Rect rect = GetPixelAdjustedRect();
        int steps = Mathf.Max(1, subdivisions);
        int side = steps + 1;

        for (int y = 0; y <= steps; y++)
        {
            float vertical = (float)y / steps;
            for (int x = 0; x <= steps; x++)
            {
                float horizontal = (float)x / steps;
                float edgeFactor = Mathf.SmoothStep(
                    0f,
                    1f,
                    Mathf.Max(Mathf.Abs(horizontal - 0.5f) * 2f, Mathf.Abs(vertical - 0.5f) * 2f));
                Color color = Color.Lerp(centerColor, edgeColor, edgeFactor);
                color = Color.Lerp(color, lowerEdgeColor, (1f - vertical) * 0.35f);

                UIVertex vertex = UIVertex.simpleVert;
                vertex.color = color;
                vertex.position = new Vector3(
                    Mathf.Lerp(rect.xMin, rect.xMax, horizontal),
                    Mathf.Lerp(rect.yMin, rect.yMax, vertical));
                vertex.uv0 = new Vector2(horizontal, vertical);
                vertexHelper.AddVert(vertex);
            }
        }

        for (int y = 0; y < steps; y++)
        {
            for (int x = 0; x < steps; x++)
            {
                int bottomLeft = y * side + x;
                int topLeft = bottomLeft + side;
                vertexHelper.AddTriangle(bottomLeft, topLeft, topLeft + 1);
                vertexHelper.AddTriangle(bottomLeft, topLeft + 1, bottomLeft + 1);
            }
        }
    }
}
