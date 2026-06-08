using UnityEngine;

public class DiamondPopupManager : MonoBehaviour
{
    public GameObject diamondPopup;

    public void OpenDiamondPopup()
    {
        diamondPopup.SetActive(true);
    }

    public void CloseDiamondPopup()
    {
        diamondPopup.SetActive(false);
    }
}