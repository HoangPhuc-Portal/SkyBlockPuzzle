using System.IO;
using System.Linq;
using System.Text;
using BlockBlast.Data;
using BlockBlast.Shape;
using SkyBlock.Difficulty;
using UnityEditor;
using UnityEngine;

public static class ShapeTierAnalyzer
{
    [MenuItem("Block Blast/DDA/Analyze Shape Tiers")]
    private static void Print() => Analyze();

    public static string Analyze()
    {
        var tray = Object.FindFirstObjectByType<TrayManager>();
        var shapes = tray != null
            ? ReadTray(tray)
            : AssetDatabase.FindAssets("t:ShapeData", new[] { "Assets/_Project/ScriptableObjects/Shapes" })
                .Select(id => AssetDatabase.LoadAssetAtPath<ShapeData>(AssetDatabase.GUIDToAssetPath(id))).ToArray();
        var text = new StringBuilder("Shape | cells | bbox | fill | variants | positions on empty board | concavity | tier → suggestion\n");
        foreach (var shape in shapes.Where(s => s != null).Distinct().OrderBy(s => s.name))
        {
            var directions = shape.Variants();
            var masks = directions.Select(v =>
            {
                ulong mask = 0;
                foreach (var cell in v.Cells) mask |= 1UL << (cell.x * 8 + cell.y);
                return mask;
            }).ToArray();
            var catalog = new ShapeCatalog(new[] { new ShapeDefinition((DifficultyTier)shape.difficulty, masks) });
            if (catalog.VariantCount == 0)
            {
                Debug.LogWarning("Shape tier analysis skipped an invalid asset: " + shape.name, shape);
                continue;
            }

            string path = AssetDatabase.GetAssetPath(shape);
            if (File.Exists(path) && !File.ReadLines(path).Any(line => line.StartsWith("  difficulty:")))
                Debug.LogWarning("ShapeData has no explicit serialized tier: " + path, shape);
            var variants = Enumerable.Range(0, catalog.VariantCount).Select(catalog.GetVariant).ToArray();
            var first = variants[0];
            float fill = first.Cells / (float)(first.Width * first.Height);
            int longest = Mathf.Max(first.Width, first.Height);
            var suggestion = longest >= 5 || first.Cells >= 7 || (longest >= 3 && fill <= .56f)
                ? DifficultyTier.Hard
                : first.Cells <= 3 || (first.Width == 2 && first.Height == 2) ? DifficultyTier.Easy : DifficultyTier.Medium;
            string bounds = string.Join(", ", variants.Select(v => v.Width + "×" + v.Height).Distinct());
            text.AppendLine($"{shape.name} | {first.Cells} | {bounds} | {fill:P0} | {variants.Length} | " +
                $"{variants.Sum(v => v.PositionCount)} | {first.Concavity} | {shape.difficulty} → {suggestion}");
        }
        string report = text.ToString();
        Debug.Log(report);
        return report;
    }

    private static ShapeData[] ReadTray(TrayManager tray)
    {
        var list = new SerializedObject(tray).FindProperty("availableShapes");
        var shapes = new ShapeData[list.arraySize];
        for (int i = 0; i < shapes.Length; i++)
            shapes[i] = list.GetArrayElementAtIndex(i).objectReferenceValue as ShapeData;
        return shapes;
    }
}
