using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Settings")]
    public bool useModernInputSystem = false;
    
    // Nếu dùng Input mới, kéo InputActionAsset vào đây
    public UnityEngine.InputSystem.InputActionAsset inputAsset; 

    [Header("UI References")]
    [Tooltip("Kéo Panel Pause Menu vào đây để tự động mở khi nhấn ESC")]
    [SerializeField] private PauseMenuView pauseMenuView; 

    private IInputService _inputService;
    
    // Đã sửa IUIView thành BaseUIView để đồng bộ với kiểu dữ liệu của tham số trong hàm OpenUI
    private Stack<BaseUIView> _uiStack = new Stack<BaseUIView>();

    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Khởi tạo Input Service (Dependency Injection cục bộ)
        if (useModernInputSystem)
        {
            _inputService = new ModernInputService(inputAsset); // Bỏ comment nếu bạn đã setup gói Modern Input
        }
        else
        {
            _inputService = new LegacyInputService();
        }
    }

    private void Update()
    {
        // Lắng nghe phím Cancel (Esc/Back)
        if (_inputService != null && _inputService.GetActionDown("Cancel"))
        {
            if (_uiStack.Count > 0)
            {
                // Đóng UI đang mở trên cùng (Ví dụ: Đang mở Settings thì tắt Settings)
                Back();
            }
            else if (pauseMenuView != null && !pauseMenuView.IsActive)
            {
                // Nếu không có UI nào đang mở, phím Esc sẽ tự động mở Pause Menu
                OpenUI(pauseMenuView);
            }
        }
    }

    public void OpenUI(BaseUIView uiView)
    {
        if (uiView == null) return;
        
        // Nếu muốn mở UI mới thì ẩn UI cũ đi
        if (_uiStack.Count > 0) _uiStack.Peek().Hide();

        uiView.Show();
        _uiStack.Push(uiView);
    }

    // Đã đổi tên từ CloseTopUI thành Back để khớp với lệnh gọi từ các script khác
    public void Back()
    {
        if (_uiStack.Count == 0) return;

        BaseUIView topUI = _uiStack.Pop();
        topUI.Hide();

        // Hiển thị lại UI bên dưới nó (nếu có)
        if (_uiStack.Count > 0) _uiStack.Peek().Show();
    }

    // API để truy xuất hệ thống Input (dùng cho việc tạo nút Rebind Key)
    public IInputService GetInputService() => _inputService;
}