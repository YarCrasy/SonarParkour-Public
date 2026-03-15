using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSelected : MonoBehaviour, ISelectHandler, IPointerClickHandler
{
    [SerializeField] MainMenuSonar sonar;
    static bool ignoreFirst = false;
    int lastEmitFrame = -1;

    public void OnSelect(BaseEventData eventData)
    {
        if (ignoreFirst)
        {
            ignoreFirst = false;
            return;
        }

        EmitFromCenter();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        EmitFromCenter();
    }

    void EmitFromCenter()
    {
        if (sonar == null)
            return;

        if (lastEmitFrame == Time.frameCount)
            return;

        lastEmitFrame = Time.frameCount;

        RectTransform rect = transform as RectTransform;
        Vector3 world = rect.TransformPoint(rect.rect.center);
        sonar.EmitWave(world);
    }
}
