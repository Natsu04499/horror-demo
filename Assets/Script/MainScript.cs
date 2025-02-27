using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainScript : MonoBehaviour
{
   public void PlatGame()
   {
       SceneManager.LoadScene(1);
   }    

   public void ExitGame()
   {
       Application.Quit();
   }
}
