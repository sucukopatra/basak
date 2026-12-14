using UnityEngine;

public class PressButton : MonoBehaviour
{
    public SlideOpen[] slide;
    public Light lamp;
    public Color pressedColor = new Color(0.3f, 1f, 0.4f);

    public bool Pressed { get; private set; }

    public void Press()
    {
        if (Pressed) return;
        Pressed = true;
        foreach (var s in slide) s.Open();
        if (lamp != null) lamp.color = pressedColor;
    }
}
