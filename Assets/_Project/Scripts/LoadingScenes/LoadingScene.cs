using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_WEBGL
using YG;
#endif


public class LoadingScene : MonoBehaviour
{
    [SerializeField] private Image _bar;
    [SerializeField] private TMP_Text _txt;
    private float _progress;
    private string _nameLvl;
    private SavingManagement _savingManagement;
    private Coroutine _initialParameters, _loadAsync;
    private WaitForSeconds _ws = new WaitForSeconds(0.1f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _initialParameters = StartCoroutine(InitialParameters());
    }

    private IEnumerator InitialParameters()
    {
        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
        if (_savingManagement != null)
        {
            _nameLvl = _savingManagement.GetString("LoadingScene");
            _loadAsync = StartCoroutine(LoadAsync(_nameLvl));
            yield break;
        }
        else
        {
            yield return null;
        }
    }

    IEnumerator LoadAsync(string scen)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(scen);
#if UNITY_WEBGL
        if (asyncLoad.isDone)
            YG2.GameReadyAPI();
#endif
        while (!asyncLoad.isDone)
        {
            _progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            _txt.text = (_progress * 100).ToString() + " %";
            _bar.fillAmount = asyncLoad.progress;
            yield return null;
        }
    }
}
