using UnityEngine;

public class MissionsPopupManager : MonoBehaviour
{
    public GameObject missionsPopup;

    public void OpenPopup()
    {
        missionsPopup.SetActive(true);
    }

    public void ClosePopup()
    {
        missionsPopup.SetActive(false);
    }
}