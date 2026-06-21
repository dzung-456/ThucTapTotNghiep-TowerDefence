using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                        IPointerDownHandler, IPointerUpHandler
{
    public bool isMouseOver = false;

    // PC — chuột vào
    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;
        UIManager.Instance.SetHoveringState(true);
    }

    // PC — chuột ra
    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;
        UIManager.Instance.SetHoveringState(false);
    }

    // Mobile — ngón tay chạm vào UI
    public void OnPointerDown(PointerEventData eventData)
    {
        isMouseOver = true;
        UIManager.Instance.SetHoveringState(true);
    }

    // Mobile — ngón tay nhấc lên
    // Delay 1 frame để nút xử lý onClick xong mới reset
    public void OnPointerUp(PointerEventData eventData)
    {
        StartCoroutine(ResetNextFrame());
    }

    private IEnumerator ResetNextFrame()
    {
        yield return null;
        isMouseOver = false;
        UIManager.Instance.SetHoveringState(false);
    }
}
