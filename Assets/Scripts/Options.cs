using DG.Tweening;
using UnityEngine;

public class Options : MonoBehaviour
{

    [SerializeField] private RectTransform optionsPanel;
    [SerializeField] private CanvasGroup optionsCanvasGroup;

    [SerializeField] private Vector2 shownPosition = new Vector2(0f, 18f);
    [SerializeField] private Vector2 hiddenPosition = new Vector2(0f, 1288f);
    [SerializeField] private float slideDuration = 0.5f;

    public void SlideIn()
    {
        optionsPanel.DOKill();

        optionsCanvasGroup.interactable = false;
        optionsCanvasGroup.blocksRaycasts = false;

        optionsPanel.DOAnchorPos(shownPosition, slideDuration)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                optionsCanvasGroup.interactable = true;
                optionsCanvasGroup.blocksRaycasts = true;
            });
    }

    public void SlideOut()
    {
        optionsPanel.DOKill();

        optionsCanvasGroup.interactable = false;
        optionsCanvasGroup.blocksRaycasts = false;

        optionsPanel.DOAnchorPos(hiddenPosition, slideDuration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true);
    }
}
