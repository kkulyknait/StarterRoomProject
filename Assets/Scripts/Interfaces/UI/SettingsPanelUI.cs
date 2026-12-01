using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private StringVariable playerName;
    [SerializeField] private IntVariable playerLevel;
    [SerializeField] private FloatVariable masterVolume;
    [SerializeField] private BoolVariable muted;

    [Header("Controls")]
    [SerializeField] private TMP_InputField nameField;
    [SerializeField] private Slider levelSlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle muteToggle;

    public void Refresh()
    {
        nameField.SetTextWithoutNotify(playerName.Value);
        levelSlider.SetValueWithoutNotify(playerLevel.Value);
        volumeSlider.SetValueWithoutNotify(masterVolume.Value);
        muteToggle.SetIsOnWithoutNotify(muted.Value);
    }

    public void SetName(string value) => playerName.Value = value;
    public void SetLevel(float value) => playerLevel.Value = Mathf.RoundToInt(value);
    public void SetVolume(float value) => masterVolume.Value = value;
    public void SetMuted(bool value) => muted.Value = value;

}
