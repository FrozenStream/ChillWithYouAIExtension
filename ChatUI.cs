#region 程序集 Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// D:\SteamLibrary\steamapps\common\Chill with You Lo-Fi Story\Chill With You_Data\Managed\Assembly-CSharp.dll
// Decompiled with ICSharpCode.Decompiler 9.1.0.7988
#endregion


using Bulbul;
using DG.Tweening;
using AIExtension;
using R3;
using UnityEngine;
using UnityEngine.UI;

public class ChatUI : MonoBehaviour
{

    public ChatService _chatService;

    public SystemSeService _systemSeService;

    public ChangeOrderService _changeOrderService;

    public InteractableUI _facilityOpenButton;


    public CurrentChatUI _currentChatUI;


    private DraggableUI _draggableUI;

    private Button _noteCloseButton;

    private CanvasGroup _canvasGroup;

    private InteractableUI _currentInteractableUI;

    private RectTransform _rectTransform;

    private Tween _moveTween;

    private Tween _fadeTween;

    private bool _isActive;

    private RectTransform rectTransform
    {
        get
        {
            if (!_rectTransform)
            {
                _rectTransform = base.transform as RectTransform;
            }

            return _rectTransform;
        }
    }

    public void Setup(FacilityChat facilityChat)
    {
        Plugin.Logger.LogInfo("ChatUI Setup");
        _draggableUI = GetComponentInChildren<DraggableUI>();
        _noteCloseButton = transform.Find("CloseButtonUI").GetComponent<Button>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _chatService = MManager._chatService;
        _currentChatUI = GetComponent<CurrentChatUI>();

        ObservableSubscribeExtensions.Subscribe(_noteCloseButton.OnClickAsObservable(), delegate
        {
            _chatService.CloseNote();
            _systemSeService.PlayCancel();
        }).AddTo(this);
        ObservableSubscribeExtensions.Subscribe(_chatService.OnCloseNote, delegate
        {
            Deactivate();
        }).AddTo(this);
        _currentChatUI.Setup();
        _draggableUI.Setup();
        _rectTransform = base.transform as RectTransform;
    }

    public void UpdateUI()
    {
        if (_draggableUI.IsDrag())
        {
            Graphic component = base.gameObject.GetComponent<Graphic>();
            Vector3 position = _draggableUI.CalculateDragPos(component, base.transform.position);
            base.transform.position = position;
        }
    }

    public bool IsActive()
    {
        return _isActive;
    }

    public void Activate()
    {
        Plugin.Logger.LogInfo("Chat UI Activate");

        _changeOrderService.BringToFront((ChangeOrderService.OrderItemType)Plugin.UI_ID);
        _isActive = true;
        _facilityOpenButton.ActivateUseUI();
        base.gameObject.SetActive(value: true);
        _moveTween?.Kill();
        _fadeTween?.Kill();
        InitializePosition();
        float endValue = -62f;
        _moveTween = _rectTransform.DOAnchorPosY(endValue, 0.2f);
        _fadeTween = _canvasGroup.DOFade(1f, 0.2f);
    }

    public void Deactivate()
    {
        Plugin.Logger.LogInfo("Chat UI Deactivate");

        _isActive = false;
        _facilityOpenButton.DeactivateUseUI();
        _moveTween?.Kill();
        _fadeTween?.Kill();
        float endValue = _rectTransform.anchoredPosition.y + -8f;
        _moveTween = _rectTransform.DOAnchorPosY(endValue, 0.2f);
        _fadeTween = _canvasGroup.DOFade(0f, 0.2f).OnComplete(delegate
        {
            base.gameObject.SetActive(value: false);
        });
    }

    public void InitializePosition()
    {
        rectTransform.anchoredPosition = new Vector3(-150f, -70f, 0f);
    }
}