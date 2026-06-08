using UnityEngine;

public class DailyRewardsPopupManager : MonoBehaviour
{
    public GameObject dailyRewardsPopup;

    public void OpenPopup()
    {
        dailyRewardsPopup.SetActive(true);
    }

    public void ClosePopup()
    {
        dailyRewardsPopup.SetActive(false);
    }
}
