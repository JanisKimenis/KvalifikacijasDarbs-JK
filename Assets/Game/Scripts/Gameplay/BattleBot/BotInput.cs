using UnityEngine;

// All player input in ONE place. If you move to the new Input System, only this file changes.
// (Uses the legacy Input class: Project Settings > Player > Active Input Handling must be "Input Manager" or "Both".)
public static class BotInput
{
    public static float Horizontal => Input.GetAxisRaw("Horizontal");   // A/D
    public static float Vertical => Input.GetAxisRaw("Vertical");       // W/S
    public static Vector2 Move => Vector2.ClampMagnitude(new Vector2(Horizontal, Vertical), 1f);

    public static bool PrimaryHeld => Input.GetMouseButton(0);          // left click
    public static bool SecondaryHeld => Input.GetMouseButton(1);        // right click
    public static bool SlowHeld => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

    public static Vector2 MouseWorld(Camera cam) =>
        cam != null ? (Vector2)cam.ScreenToWorldPoint(Input.mousePosition) : Vector2.zero;
}