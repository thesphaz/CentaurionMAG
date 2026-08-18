using UnityEngine;
using UnityEngine.UI;

public class LevelUpCard : MonoBehaviour
{
    public Text title;
    public Text desc;
    public Image icon;
    Upgrade data;
    LevelUpUI root;

    public void Setup(Upgrade up, LevelUpUI r)
    {
        data = up; root = r;
        title.text = up.title;
        desc.text = up.description;
    }

    public void OnClick()
    {
        root.OnChoose(data);
    }
}
