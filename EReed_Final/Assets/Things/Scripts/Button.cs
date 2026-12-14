using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public class SceneButton : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Final";

        public void SwitchToGameScene()
        {
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
