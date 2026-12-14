using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public static class BuildFurniTrashIndicator
{
    const string Root = "Assets/Sprites/FurniTrashUI/FurniTrashIndicators/";
    static Sprite Get(string key)
    {
        string path = Root + "Sprites/" + key + ".png";
        var t = AssetImporter.GetAtPath(path) as TextureImporter;
        if (t == null) throw new System.Exception("Missing " + path);
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.spritePixelsPerUnit = 100;
        t.mipmapEnabled = false;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.npotScale = TextureImporterNPOTScale.None;
        t.alphaIsTransparency = true;
        t.SaveAndReimport();
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (!s) throw new System.Exception("Could not load " + path);
        return s;
    }
    static Image Add(Transform parent, string key, int y)
    {
        var img = new GameObject(key, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(parent,false);
        img.sprite = Get(key);
        img.SetNativeSize();
        img.rectTransform.anchoredPosition = new Vector2(0,y);
        img.raycastTarget = false;
        return img;
    }
    [MenuItem("Tools/FurniTrash/Build Indicator")]
    static void Build()
    {
        var go = new GameObject("Indicator", typeof(RectTransform), typeof(Canvas));
        try
        {
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(36,32);
            rt.localScale = Vector3.one / 32f;
            var f = go.AddComponent<FurniTrashIndicator>();
            var bubble = Add(rt,"Bubble",4);
            f.icon = Add(bubble.transform,"Working",2);
            f.track = Add(rt,"Track",-13);
            f.fill = Add(f.track.transform,"FillWork",0);
            f.fill.type = Image.Type.Filled;
            f.fill.fillMethod = Image.FillMethod.Horizontal;
            f.fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            f.working = f.icon.sprite;
            f.blue = f.fill.sprite;
            f.green = Get("FillCalm"); f.amber = Get("FillLow"); f.red = Get("FillUrgent");
            f.waiting = new Sprite[]{Get("Wait0"),Get("Wait1"),Get("Wait2")};
            f.ready = Get("Ready"); f.patient = Get("Patient");
            f.hourglass = Get("Hourglass"); f.urgent = Get("Urgent"); f.paused = Get("Paused");
            f.icon.name = "Icon"; f.fill.name = "Fill";
            f.SetProgress(.5f);
            var path = AssetDatabase.GenerateUniqueAssetPath(Root+"Indicator.prefab");
            Selection.activeObject = PrefabUtility.SaveAsPrefabAsset(go,path);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
