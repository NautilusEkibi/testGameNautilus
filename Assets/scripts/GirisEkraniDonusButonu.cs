using UnityEngine;
using UnityEngine.SceneManagement;

public class GirisEkraniDonusButonu : MonoBehaviour
{
    public void GirisEkraninaDon()
    {
        DersSecimVerisi.AnaMenuyeDon();
        SceneManager.LoadScene("AnaMenu");
    }
}
