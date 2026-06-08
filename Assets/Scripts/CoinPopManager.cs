using UnityEngine;

public class CoinPopupManager : MonoBehaviour
{
    public GameObject coinPopup;

    public void OpenPopup()
    {
        coinPopup.SetActive(true);
    }

    public void ClosePopup()
    {
        coinPopup.SetActive(false);
    }
}