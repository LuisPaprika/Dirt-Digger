using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HiddenItemData))]
public class HiddenItemDataEditor : Editor
{
    private HiddenItemData item;

    private void OnEnable()
    {
        item = (HiddenItemData)target;
        item.Resize();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        item.Resize();

        GUILayout.Space(20);

        DrawSpriteGridEditor();

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(item);
        }
    }


    private void DrawSpriteGridEditor()
    {
        if (item.sprite == null)
        {
            EditorGUILayout.HelpBox(
                "Assign a sprite first.",
                MessageType.Info
            );
            return;
        }


        Texture2D texture = item.sprite.texture;
        Rect spriteRect = item.sprite.textureRect;


        // Keep sprite aspect ratio
        float aspect = spriteRect.width / spriteRect.height;

        Rect previewRect = GUILayoutUtility.GetAspectRect(aspect);


        // Convert sprite rectangle to UV coordinates
        Rect uv = new Rect(
            spriteRect.x / texture.width,
            1f - (spriteRect.y + spriteRect.height) / texture.height,
            spriteRect.width / texture.width,
            spriteRect.height / texture.height
        );


        // Draw sprite background
        GUI.DrawTextureWithTexCoords(
            previewRect,
            texture,
            uv
        );


        float cellWidth = previewRect.width / item.width;
        float cellHeight = previewRect.height / item.height;


        Event e = Event.current;


        for (int y = 0; y < item.height; y++)
        {
            for (int x = 0; x < item.width; x++)
            {

                Rect cellRect = new Rect(
                    previewRect.x + x * cellWidth,
                    previewRect.y + 
                    (item.height - 1 - y) * cellHeight,
                    cellWidth,
                    cellHeight
                );


                // Draw active cells
                if (item.GetCell(x, y))
                {
                    EditorGUI.DrawRect(
                        cellRect,
                        new Color(0, 1, 0, 0.35f)
                    );
                }


                // Draw grid lines
                Handles.color = Color.white;
                Handles.DrawSolidRectangleWithOutline(
                    cellRect,
                    Color.clear,
                    Color.white
                );


                // Detect click
                if (e.type == EventType.MouseDown &&
                    e.button == 0 &&
                    cellRect.Contains(e.mousePosition))
                {
                    item.SetCell(
                        x,
                        y,
                        !item.GetCell(x, y)
                    );

                    GUI.changed = true;

                    e.Use();
                }
            }
        }
    }
}