using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartOver : MonoBehaviour
{
    private StartSettings _startSettings;
    private Coroutine _initialSettings;

    private void Start()
    {
        _initialSettings = StartCoroutine(InitialSettings());
    }

    private IEnumerator InitialSettings()
    {
        if (_initialSettings == null)
            _startSettings = GameObject.Find("StartSettings").GetComponent<StartSettings>();
        if (_startSettings != null)
        {
            yield break;
        }
        else
        {
            yield return null;
        }
    }


    public void But_StartOver()
    {
        _startSettings.StartOver();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
