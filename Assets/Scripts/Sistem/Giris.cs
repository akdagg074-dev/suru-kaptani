using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// Klavye, fare/dokunmatik ve oyun kolu girdilerini tek yerde toplar.
public static class Giris
{
    public static Vector2 Yon(Vector2 balikKonumu, Camera kamera)
    {
        Vector2 yon = Vector2.zero;

        var k = Keyboard.current;
        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) yon.x -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) yon.x += 1;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) yon.y -= 1;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) yon.y += 1;
        }

        var g = Gamepad.current;
        if (g != null) yon += g.leftStick.ReadValue() + g.dpad.ReadValue();

        var p = Pointer.current;
        if (yon == Vector2.zero && p != null && p.press.isPressed && !ArayuzUstunde())
        {
            Vector2 hedef = kamera.ScreenToWorldPoint(p.position.ReadValue());
            Vector2 fark = hedef - balikKonumu;
            if (fark.magnitude > 0.4f) yon = fark / 2f;
        }
        return Vector2.ClampMagnitude(yon, 1);
    }

    public static bool Atilim
    {
        get
        {
            var k = Keyboard.current;
            var f = Mouse.current;
            var g = Gamepad.current;
            return (k != null && (k.spaceKey.wasPressedThisFrame || k.leftShiftKey.wasPressedThisFrame))
                || (f != null && f.rightButton.wasPressedThisFrame)
                || (g != null && g.buttonSouth.wasPressedThisFrame);
        }
    }

    public static bool Duraklat
    {
        get
        {
            var k = Keyboard.current;
            var g = Gamepad.current;
            return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
                || (g != null && g.startButton.wasPressedThisFrame);
        }
    }

    public static bool Onay
    {
        get
        {
            var k = Keyboard.current;
            return k != null && (k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame);
        }
    }

    public static bool Bitir
    {
        get
        {
            var k = Keyboard.current;
            return k != null && k.enterKey.wasPressedThisFrame;
        }
    }

    static bool ArayuzUstunde() => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
}
