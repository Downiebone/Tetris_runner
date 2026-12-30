using UnityEngine;
using UnityEditor;

public class CellarObjectEditor : EditorWindow
{
    private CellarPlacableObj target;
    private int spriteIndex;

    private Vector2 topLeft;
    private Vector2 topRight;
    private Vector2 botLeft;
    private Vector2 botRight;

    private int currentCorner = 0;

    private string[] cornerNames =
    {
        "Top Left",
        "Top Right",
        "Bottom Left",
        "Bottom Right"
    };

    [MenuItem("Tools/Cellar Object Editor")]
    public static void OpenWindow()
    {
        GetWindow<CellarObjectEditor>("Cellar Object Editor");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField(
            "Cellar Object Editor",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        target = (CellarPlacableObj)EditorGUILayout.ObjectField(
            "Target Object",
            target,
            typeof(CellarPlacableObj),
            false
        );

        if (target == null)
        {
            EditorGUILayout.HelpBox(
                "Select a CellarPlacableObj to begin.",
                MessageType.Info
            );
            return;
        }

        // Draw all ScriptableObject fields except corners.
        SerializedObject so = new SerializedObject(target);
        so.Update();

        SerializedProperty prop = so.GetIterator();

        bool enterChildren = true;

        while (prop.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (prop.name == "CellarObjCorners")
                continue;

            EditorGUILayout.PropertyField(prop, true);
        }

        so.ApplyModifiedProperties();

        EditorGUILayout.Space();

        // Sprite selection
        if (target.SpriteAndVariance == null ||
            target.SpriteAndVariance.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "Assign at least one sprite.",
                MessageType.Warning
            );
            return;
        }

        spriteIndex = Mathf.Clamp(
            spriteIndex,
            0,
            target.SpriteAndVariance.Length - 1
        );

        spriteIndex = EditorGUILayout.IntSlider(
            "Sprite Index",
            spriteIndex,
            0,
            target.SpriteAndVariance.Length - 1
        );

        Sprite sprite = target.SpriteAndVariance[spriteIndex];

        if (sprite == null)
            return;

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Click the four corners",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Current selection: " + cornerNames[currentCorner],
            MessageType.Info
        );

        Rect imageRect = GUILayoutUtility.GetRect(
            300, 300,
            GUILayout.ExpandWidth(true)
        );

        // Maintain sprite aspect ratio.
        float aspect = sprite.rect.width / sprite.rect.height;

        float width = Mathf.Min(
            imageRect.width,
            imageRect.height * aspect
        );

        float height = width / aspect;

        imageRect = new Rect(
            imageRect.center.x - width / 2,
            imageRect.center.y - height / 2,
            width,
            height
        );

        // Draw the sprite, including support for atlas subrects.
        Rect textureRect = sprite.textureRect;

        Rect uv = new Rect(
            textureRect.x / sprite.texture.width,
            textureRect.y / sprite.texture.height,
            textureRect.width / sprite.texture.width,
            textureRect.height / sprite.texture.height
        );

        GUI.DrawTextureWithTexCoords(
            imageRect,
            sprite.texture,
            uv
        );

        HandleSpriteClick(imageRect, sprite);

        // Draw selected corner markers.
        DrawMarker(imageRect, topLeft, sprite, "TL");
        DrawMarker(imageRect, topRight, sprite, "TR");
        DrawMarker(imageRect, botLeft, sprite, "BL");
        DrawMarker(imageRect, botRight, sprite, "BR");

        EditorGUILayout.Space();

        if (GUILayout.Button("Reset Corner Selection"))
        {
            currentCorner = 0;

            topLeft = Vector2.zero;
            topRight = Vector2.zero;
            botLeft = Vector2.zero;
            botRight = Vector2.zero;
        }

        if (GUILayout.Button("Apply Corners to ScriptableObject"))
        {
            Undo.RecordObject(target, "Set Object Corners");

            if (target.CellarObjCorners == null)
                target.CellarObjCorners =
                    new CellarObjectsCorners();

            target.CellarObjCorners.TopLeft = topLeft;
            target.CellarObjCorners.TopRight = topRight;
            target.CellarObjCorners.BotLeft = botLeft;
            target.CellarObjCorners.BotRight = botRight;

            EditorUtility.SetDirty(target);
            AssetDatabase.SaveAssets();
        }
    }

    private void HandleSpriteClick(Rect imageRect, Sprite sprite)
    {
        Event e = Event.current;

        if (e.type != EventType.MouseDown ||
            e.button != 0 ||
            !imageRect.Contains(e.mousePosition))
            return;

        float width = sprite.rect.width;
        float height = sprite.rect.height;
        float ppu = sprite.pixelsPerUnit;

        // Convert mouse position to sprite pixel coordinates
        float pixelX =
            (e.mousePosition.x - imageRect.x) / imageRect.width * width;

        float pixelY =
            (1f - (e.mousePosition.y - imageRect.y) / imageRect.height) * height;

        // Snap to pixel edges
        pixelX = Mathf.Round(pixelX);
        pixelY = Mathf.Round(pixelY);

        // Convert to pivot-relative Unity units
        Vector2 position = new Vector2(
            (pixelX - sprite.pivot.x) / ppu,
            (pixelY - sprite.pivot.y) / ppu
        );

        switch (currentCorner)
        {
            case 0: topLeft = position; break;
            case 1: topRight = position; break;
            case 2: botLeft = position; break;
            case 3: botRight = position; break;
        }

        currentCorner++;

        if (currentCorner > 3)
            currentCorner = 0;

        e.Use();
        Repaint();
    }

    private void DrawMarker(
    Rect imageRect,
    Vector2 position,
    Sprite sprite,
    string label)
    {
        float ppu = sprite.pixelsPerUnit;

        float pixelX = position.x * ppu + sprite.pivot.x;
        float pixelY = position.y * ppu + sprite.pivot.y;

        float x = imageRect.x +
            pixelX / sprite.rect.width * imageRect.width;

        float y = imageRect.y +
            (1f - pixelY / sprite.rect.height) * imageRect.height;

        Vector2 screenPosition = new Vector2(x, y);

        // Draw marker
        Rect markerRect = new Rect(
            screenPosition.x - 5,
            screenPosition.y - 5,
            10,
            10
        );
        Rect markerInRect = new Rect(
            screenPosition.x - 2.5f,
            screenPosition.y - 2.5f,
            5,
            5
        );
        EditorGUI.DrawRect(markerRect, Color.green);
        EditorGUI.DrawRect(markerInRect, Color.red);

        // Draw coordinate label
        GUIStyle style = new GUIStyle(EditorStyles.boldLabel);
        style.normal.textColor = Color.green;
        style.fontSize = 11;
        style.hover = style.normal;
        style.active = style.normal;
        style.focused = style.normal;

        float textWidth = 150;
        float textHeight = 20;
        float offset = 10;
        Rect textRect;
        if (label == "TR" || label == "BR")
        {
            style.alignment = TextAnchor.MiddleRight;
            textRect = new Rect(
                screenPosition.x - offset - textWidth,
                screenPosition.y - textHeight / 2,
                textWidth,
                textHeight
            );
        }
        else
        {
            style.alignment = TextAnchor.MiddleLeft;

            textRect = new Rect(
                screenPosition.x + offset,
                screenPosition.y - textHeight / 2,
                textWidth,
                textHeight
            );
        }
        

        string value = $"{label}: ({position.x:F3}, {position.y:F3})";

        GUI.Label(textRect, value, style);
    }
}