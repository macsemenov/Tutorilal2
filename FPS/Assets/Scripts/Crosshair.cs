using UnityEngine;

public class Crosshair : MonoBehaviour
{
    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint ||
            Cursor.lockState != CursorLockMode.Locked) return;

        int x = Screen.width / 2;
        int y = Screen.height / 2;
        Color previous = GUI.color;
        Bar(x - 11, y - 1, 7, 2);
        Bar(x + 4, y - 1, 7, 2);
        Bar(x - 1, y - 11, 2, 7);
        Bar(x - 1, y + 4, 2, 7);
        GUI.color = previous;
    }

    private static void Bar(int x, int y, int width, int height)
    {
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x - 1, y - 1, width + 2, height + 2), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
    }
}
