using UnityEngine;

public class DPBatchPopupManager : MonoBehaviour
{
    public GameObject dpBatchPopup;

    public void OpenPopup()
    {
        dpBatchPopup.SetActive(true);
    }

    public void ClosePopup()
    {
        dpBatchPopup.SetActive(false);
    }
}