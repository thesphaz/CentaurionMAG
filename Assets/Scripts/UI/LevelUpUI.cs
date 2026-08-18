using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    public RectTransform container;
    public GameObject cardPrefab;

    public void ShowOptions(Upgrade[] options)
    {
        for (int i = 0; i < options.Length; i++)
        {
            var go = Instantiate(cardPrefab, container);
            var c = go.GetComponent<LevelUpCard>();
            c.Setup(options[i], this);
        }
        // UI uses unscaled time for animations; already paused the main simulation
    }

    public void OnChoose(Upgrade u)
    {
        // apply upgrade (simple global application)
        UpgradeManager.I.ApplyUpgrade(u);
        Destroy(gameObject);
        GameManager.I.ResumeGame();
    }
}
