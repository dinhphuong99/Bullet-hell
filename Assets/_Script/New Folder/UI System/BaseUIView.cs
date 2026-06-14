using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class BaseUIView : MonoBehaviour, IUIView
{
    protected CanvasGroup canvasGroup;

    public bool IsActive => gameObject.activeSelf;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        OnShow();
    }

    public virtual void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
        OnHide();
    }

    // Template Methods cho các class con (Polymorphism)
    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
}
