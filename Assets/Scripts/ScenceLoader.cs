using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenceLoader : MonoBehaviour
{
    // This public function will be called by the "ButtonPVC" button.
    public void LoadPVCGameplay()
    {
        SceneManager.LoadScene("PVC_Gameplay");
    }

    // This public function will be called by the "ButtonPVP" button.
    public void LoadPVPGameplay()
    {
        SceneManager.LoadScene("PVP_Gameplay");
    }
    public void HomeMenu()
    {
        SceneManager.LoadScene("Main_Menu");
    }
}
