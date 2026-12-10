using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
#if UNITY_WEBGL
using YG;
#endif

public class LevelSelection : MonoBehaviour
{
    [Header("Улучшения общее")]
    [SerializeField] private List<PanelLvl> _panelLvls = new List<PanelLvl>();
    //private PanelLvl _panelLvl = new PanelLvl();
    private SavingManagement _savingManagement;
    [SerializeField] private Button _back;
    [SerializeField] private Button _next;
    //private int _access;
    private int _lvl;
    private int _panel;
    private Coroutine _initialParameters;

    [System.Serializable]
    public class PanelLvl
    {
        public GameObject Panel_lvl;
    }

    private void Start()
    {
        _initialParameters = StartCoroutine(InitialParameters()); 
    }
    IEnumerator InitialParameters()
    {
        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
        if (_savingManagement != null)
        {
            yield break;
        }
        else
        {
            yield return null;
        }
    }

    public void LoadLevel(int Lvl)
    {
        if (_savingManagement.GetInt("PurchasedCrystals") <= 0)
        {
#if UNITY_WEBGL
            YG2.InterstitialAdvShow(); // запуск рекламы перед уровнем
#endif
        }
        if (Lvl > 9)
        {
            _savingManagement.SetString("LoadingScene", "Lvl_" + Lvl.ToString());
            SceneManager.LoadScene("LoadingScene");
        }
        else
        {
            _savingManagement.SetString("LoadingScene", "Lvl_0" + Lvl.ToString());
            SceneManager.LoadScene("LoadingScene");
        }
    }

    //public int But_X2()
    //{
    //    return Random.Range(1, 40);
    //}

    private void LoadPanel()
    {
        _next.interactable = false;
        _back.interactable = false;
        _panel = 0;

        _lvl = _savingManagement.GetInt("Lvl");

        foreach (PanelLvl panelLvl in _panelLvls)
        {
            panelLvl.Panel_lvl.SetActive(false);
        }
        if (_lvl <= 10)
        {
            _panel = 0;
            _panelLvls[0].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = false;
        }
        else if (_lvl <= 20 && _lvl > 10)
        {
            _panel = 1;
            _panelLvls[1].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }
        else if (_lvl <= 30 && _lvl > 20)
        {
            _panel = 2;
            _panelLvls[2].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }
        else if (_lvl <= 40 && _lvl > 30)
        {
            _panel = 3;
            _panelLvls[3].Panel_lvl.SetActive(true);
            _next.interactable = false;
            _back.interactable = true;
        }
    }

    public void But_next()
    {
        foreach (PanelLvl panelLvl in _panelLvls)
        {
            panelLvl.Panel_lvl.SetActive(false);
        }
        if (_panel == 0)
        {
            _panel = 1;
            _panelLvls[1].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }
        else if (_panel == 1)
        {
            _panel = 2;
            _panelLvls[2].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }
        else if (_panel == 2)
        {
            _panel = 3;
            _panelLvls[3].Panel_lvl.SetActive(true);
            _next.interactable = false;
            _back.interactable = true;
        }
    }

    public void But_back()
    {
        foreach (PanelLvl panelLvl in _panelLvls)
        {
            panelLvl.Panel_lvl.SetActive(false);
        }
        if (_panel == 1)
        {
            _panel = 0;
            _panelLvls[0].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = false;
        }
        else if (_panel == 2)
        {
            _panel = 1;
            _panelLvls[1].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }
        else if (_panel == 3)
        {
            _panel = 2;
            _panelLvls[2].Panel_lvl.SetActive(true);
            _next.interactable = true;
            _back.interactable = true;
        }

    }

}
