using UnityEngine;

public class RangeRules : MonoBehaviour
{
    [SerializeField] private int targetsToClear = 3;
    [SerializeField] private FloatVariable clearTime;
    [SerializeField] private FloatVariable bestTime;
    [SerializeField] private GameEvent rangeCleared;
    private const string BestKey = "BestTime";
    private int cleared;

    private void Start()
    {
        bestTime.Value = PlayerPrefs.GetFloat(BestKey, 0f);
    }

    public void TargetDestroyed()
    {
        cleared++;
        if (cleared < targetsToClear) return;
        clearTime.Value = Time.timeSinceLevelLoad;
        if (bestTime.Value == 0f || clearTime.Value < bestTime.Value)
        {
            bestTime.Value = clearTime.Value;
            PlayerPrefs.SetFloat(BestKey, bestTime.Value);
            PlayerPrefs.Save();
        }
        rangeCleared.Raise(); 
        
    }
}
