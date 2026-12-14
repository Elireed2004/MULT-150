using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private string Final = "Final";

    public void LoadGame()
    {
        SceneManager.LoadScene(Final);
    }
}
