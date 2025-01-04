using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OnPlayButtonClicked()
    {
        
        SceneManager.LoadScene("SampleScene");
    }
}
