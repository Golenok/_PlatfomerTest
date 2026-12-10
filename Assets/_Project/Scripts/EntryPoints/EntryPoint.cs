
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_WEBGL
using YG;
#endif
//// Код только для редактора
//#elif !UNITY_ANDROID
//// Код не для Android
//#endif
//UNITY_WEBGL

public class EntryPoint : MonoBehaviour
{
    public static EntryPoint instance;
    private SavingManagement _savingManagement;
    private StartSettings _startSettings;
    private Coroutine _initialParameters;
    private WaitForSeconds _ws = new WaitForSeconds(0.1f);

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }
        DontDestroyOnLoad(this.gameObject);
        _initialParameters = StartCoroutine(InitialParameters());
    }
    IEnumerator InitialParameters()
    {
        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
        if (_savingManagement != null)
        {
            if (SDKEnabled())
            {
                if (_savingManagement == null)
                    _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
                if (_startSettings == null)
                    _startSettings = GameObject.Find("StartSettings").GetComponent<StartSettings>();
                _startSettings.Initialized();
                SceneManager.LoadScene("LoadingScene");
                yield break;
            }
            yield return null;
        }
        else
        {
            yield return null;
        }
    }

    private bool SDKEnabled()
    {
#if UNITY_WEBGL
        if (YG2.isSDKEnabled){
        return true;
        }
        return false;
#endif
        return true;
    }

    public void StartOver()
    {
        _initialParameters = StartCoroutine(InitialParameters());
    }

}


//#if UNITY_EDITOR
//// Код только для редактора
//#elif !UNITY_ANDROID
//// Код не для Android
//#endif
//UNITY_WEBGL

//#if UNITY_WEBGL

//#endif

//#if UNITY_EDITOR

//#elif UNITY_ANDROID

//#endif

//#if UNITY_EDITOR

//#endif