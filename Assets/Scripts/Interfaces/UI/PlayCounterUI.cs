using UnityEngine;
using TMPro;

public class PlayCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    private const string Key = "TimesPlayed";

    private void Start()
    {
        int timesPlayed = PlayerPrefs.GetInt(Key, 0) + 1;
        PlayerPrefs.SetInt(Key, timesPlayed);
        PlayerPrefs.Save();

        label.text = "Played " + timesPlayed + " times";
        
    }

}
