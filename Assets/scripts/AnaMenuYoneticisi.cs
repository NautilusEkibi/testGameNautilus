using UnityEngine;
using UnityEngine.SceneManagement;

public class AnaMenuYoneticisi : MonoBehaviour
{
    public void Basla()
    {
        SceneManager.LoadScene("girisMenusu");
    }

    public void Cik()
    {
        Application.Quit();
    }
}
