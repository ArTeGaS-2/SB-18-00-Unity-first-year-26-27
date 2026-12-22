using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuObj;

    public void SetPause()
    {
        Time.timeScale = 0f;
        pauseMenuObj.SetActive(true);
    }
    public void UnsetPause() //  < Unset замість Set
    {
        Time.timeScale = 1f; //  < 1 замість 0
        pauseMenuObj.SetActive(false); //  < false замість true
    }
    private void Update()
    {
        if (pauseMenuObj.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            UnsetPause();
        }
        else if (!pauseMenuObj.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            SetPause();
        }
    }
}
