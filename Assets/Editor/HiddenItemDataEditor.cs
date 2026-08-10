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
        Rect spriteRect = item.sprite.rect;

        const float maxPreviewSize = 400f;

        float spriteMaxDimension = Mathf.Max(spriteRect.width, spriteRect.height);
        float scale = 1f;
        scale = maxPreviewSize / spriteMaxDimension;

        float previewWidth = Mathf.Max(1f, spriteRect.width * scale);
        float previewHeight = Mathf.Max(1f, spriteRect.height * scale);

        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        Rect previewRect = GUILayoutUtility.GetRect(
            previewWidth,
            previewHeight,
            GUILayout.ExpandWidth(false),
            GUILayout.ExpandHeight(false)
        );
        previewRect.width = previewWidth;
        previewRect.height = previewHeight;

        Rect uv = new Rect(
            spriteRect.xMin / texture.width,
            1f - spriteRect.yMax / texture.height,
            spriteRect.width / texture.width,
            spriteRect.height / texture.height
        );

        GUI.DrawTextureWithTexCoords(
            previewRect,
            texture,
            uv
        );

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();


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