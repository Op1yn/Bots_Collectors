using TMPro;
using UnityEngine;

public class ResourceCountDisplay : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private TextMeshProUGUI _resourceCount;

    private void OnEnable()
    {
        _base.ResourceCountChanged += UpdateResourceCountDisplay;
    }

    private void OnDisable()
    {
        _base.ResourceCountChanged -= UpdateResourceCountDisplay;
    }

    private void UpdateResourceCountDisplay(int resourceCount)
    {
        _resourceCount.text = $"{resourceCount}";
    }
}