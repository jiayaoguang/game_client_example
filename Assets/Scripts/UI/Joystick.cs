using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    #region 可配置参数
    [Header("摇杆UI引用")]
    public Image joystickHandle;
    public Image joystickBackground;

    [Header("摇杆配置")]
    [Range(5f, 20f)] public float dragRadiusPercent = 8f;
    public bool showOnPC = false;
    [Range(0.1f, 2f)] public float pcSensitivity = 1f;
    #endregion

    #region 公开属性
    public Vector2 MoveDirection { get; private set; } = Vector2.zero;
    public bool IsDragging { get; private set; } = false;
    #endregion

    #region 私有变量
    private RectTransform _bgRect;
    private RectTransform _handleRect;
    private Canvas _canvas;
    private float _dragRadius;
    private Vector2 _bgCenterPos;
    #endregion

    #region 生命周期
    private void Awake()
    {
        try
        {
            _bgRect = joystickBackground.GetComponent<RectTransform>();
            _handleRect = joystickHandle.GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();

            if (joystickBackground == null || joystickHandle == null)
            {
                Debug.LogError("Joystick: 必须设置 joystickBackground 和 joystickHandle !");
                enabled = false;
                return;
            }

            _bgCenterPos = _bgRect.anchoredPosition;
        }
        catch
        {
            enabled = false;
        }
    }

    private void Start()
    {
        if (!enabled) return;

        UpdateDragRadius();
        SetJoystickVisible(Application.isMobilePlatform || showOnPC);
        ResetJoystick();
    }

    private void Update()
    {
        if (!enabled) return;
        if (!Application.isMobilePlatform)
        {
            UpdatePCInput();
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (!enabled) return;
        UpdateDragRadius();
    }
    #endregion

    #region 内部方法
    private void UpdateDragRadius()
    {
        if (_canvas == null || _canvas.GetComponent<RectTransform>() == null)
        {
            _dragRadius = 80f; // 安全默认值
            return;
        }

        float canvasHeight = _canvas.GetComponent<RectTransform>().rect.height;
        _dragRadius = canvasHeight * (dragRadiusPercent / 100f);
    }

    private void SetJoystickVisible(bool visible)
    {
        joystickBackground.gameObject.SetActive(visible);
        joystickHandle.gameObject.SetActive(visible);
    }

    private void UpdatePCInput()
    {
        if (IsDragging) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        MoveDirection = new Vector2(h, v).normalized * pcSensitivity;

        if (showOnPC)
        {
            if (MoveDirection.magnitude > 0.01f)
            {
                _handleRect.anchoredPosition = _bgCenterPos + MoveDirection * _dragRadius;
            }
            else
            {
                ResetJoystick();
            }
        }
    }
    #endregion

    #region 触控事件
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!enabled) return;
        IsDragging = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!enabled || !IsDragging) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _bgRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            Vector2 offset = localPoint - _bgCenterPos;
            offset = Vector2.ClampMagnitude(offset, _dragRadius);
            _handleRect.anchoredPosition = _bgCenterPos + offset;
            MoveDirection = (offset / _dragRadius).normalized;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!enabled) return;
        IsDragging = false;
        ResetJoystick();
    }

    public void ResetJoystick()
    {
        if (!enabled) return;
        _handleRect.anchoredPosition = _bgCenterPos;
        MoveDirection = Vector2.zero;
    }
    #endregion

    public Vector3 Get3DMoveDirection()
    {
        return new Vector3(MoveDirection.x, 0f, MoveDirection.y);
    }
}