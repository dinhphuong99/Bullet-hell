using UnityEngine;
using System.Collections.Generic;

public class PlayerPatternHandler : MonoBehaviour
{
    public enum FireMode { Manual, Auto }

    [Header("Settings")]
    [SerializeField] private FireMode fireMode = FireMode.Manual;
    [SerializeField] private KeyCode fireKey = KeyCode.Mouse0;

    [Header("Pattern Setup")]
    [Tooltip("Danh sách pattern mặc định khi bắt đầu")]
    // QUAN TRỌNG: Đổi sang List<BasePatternConfig> và thêm [SerializeReference]
    [SerializeReference] private List<BasePatternConfig> defaultPatterns = new();

    [Header("References")]
    [SerializeField] private PatternController patternController;

    private bool _isFiring;
    private bool _patternsInitialized;

    private void Awake()
    {
        if (patternController == null)
        {
            patternController = GetComponent<PatternController>();

            if (patternController == null)
            {
                Debug.LogError("[PlayerPatternHandler] Missing PatternController!");
            }
        }
    }

    private void Start()
    {
        InitializePatterns();
    }

    private void Update()
    {
        HandleInput();
        UpdateFiringState();
    }

    private void InitializePatterns()
    {
        if (patternController == null) return; 

        if (defaultPatterns == null || defaultPatterns.Count == 0) 
        {
            Debug.LogWarning("[PlayerPatternHandler] No default patterns assigned."); 
            return; 
        }

        patternController.SetPatterns(defaultPatterns); 
        _patternsInitialized = true; 
    }

    private void HandleInput()
    {
        if (fireMode == FireMode.Auto) 
        {
            _isFiring = true; 
            return; 
        }

        _isFiring = Input.GetKey(fireKey); 
    }

    private void UpdateFiringState()
    {
        if (patternController == null) return; 

        if (_isFiring && !_patternsInitialized) 
        {
            InitializePatterns(); 
        }

        patternController.SetFiring(_isFiring); 
    }

    // ===== PUBLIC API =====

    public void SetFireMode(FireMode mode) 
    {
        fireMode = mode; 
    }

    // Đã thay đổi: Nhận tham số List<BasePatternConfig>
    public void SetPatterns(List<BasePatternConfig> newPatterns)
    {
        if (patternController == null) return; 

        patternController.SetPatterns(newPatterns); 
        _patternsInitialized = true; 
    }

    public void StopFiring() 
    {
        _isFiring = false; 
        patternController?.SetFiring(false); 
    }
}