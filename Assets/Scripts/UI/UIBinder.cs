using TMPro;
using UnityEngine;

public class UIBinder : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textAboutPlantingFlag;
    [SerializeField] private TextMeshProUGUI _textAboutInabilityPlacementFlag;
    [SerializeField] private TextMeshProUGUI _textAboutAppointmentBotConstruction;
    [SerializeField] private BaseBuilder _baseBuilder;
    [SerializeField] private float _displayDuration;

    private void Awake()
    {
        HideFlagPlacementHint();

        _baseBuilder.FlagTaken += ShowFlagPlacementHint;
        _baseBuilder.FlagPlaced += HideFlagPlacementHint;
        _baseBuilder.FlagPlaced += HidePlacementBlockWarning;
        _baseBuilder.FlagPlacementConditionsViolated += ShowPlacementBlockWarning;
        _baseBuilder.ConditionsReceivingFlagViolated += ShowWarningAboutAssignedBot;
    }

    private void OnDisable()
    {
        _baseBuilder.FlagTaken -= ShowFlagPlacementHint;
        _baseBuilder.FlagPlaced -= HideFlagPlacementHint;
        _baseBuilder.FlagPlaced -= HidePlacementBlockWarning;
        _baseBuilder.FlagPlacementConditionsViolated -= ShowPlacementBlockWarning;
        _baseBuilder.ConditionsReceivingFlagViolated -= ShowWarningAboutAssignedBot;
    }

    private void ShowFlagPlacementHint()
    {
        _textAboutPlantingFlag.gameObject.SetActive(true);
    }

    private void HideFlagPlacementHint()
    {
        _textAboutPlantingFlag.gameObject.SetActive(false);
    }

    private void ShowPlacementBlockWarning()
    {

        _textAboutInabilityPlacementFlag.gameObject.SetActive(true);
        Invoke(nameof(HidePlacementBlockWarning), _displayDuration);
    }

    private void HidePlacementBlockWarning()
    {
        _textAboutInabilityPlacementFlag.gameObject.SetActive(false);
    }

    private void ShowWarningAboutAssignedBot()
    {
        _textAboutAppointmentBotConstruction.gameObject.SetActive(true);
        Invoke(nameof(HideWarningAboutAssignedBot), _displayDuration);
    }

    private void HideWarningAboutAssignedBot()
    {
        _textAboutAppointmentBotConstruction.gameObject.SetActive(false);
    }
}