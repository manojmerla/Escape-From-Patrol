using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
public class SCenechanger : MonoBehaviour
{
    [SerializeField] private GameObject menupanel;

    public void back()
    {
        Application.Quit();
    }

    async  void offmenu()
    { 
        await Task.Delay(1000);
        menupanel.SetActive(false);
    }

    public void retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}