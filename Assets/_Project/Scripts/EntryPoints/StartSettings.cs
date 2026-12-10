using Unity.VisualScripting;
using UnityEngine;
#if UNITY_WEBGL
using YG;
#endif

public class StartSettings : MonoBehaviour
{
    private int _firstLaunch;
    private SavingManagement _savingManagement;


    public void Initialized()
    {
        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();

        _firstLaunch = _savingManagement.GetInt("firstLaunch");
        if (_firstLaunch == 0)
        {
            SettingParameters();
            SettingParametersEnemy();
            SettingParametersPlayer();
        }
    }

    private void SettingParameters()
    {
#if UNITY_WEBGL
        YG2.SetLeaderboard("Top", 0);
#endif
        if (_savingManagement.GetInt("Premium") >= 1)
            _savingManagement.SetInt("Premium", 0);                 
        //_savingManagement.SetString("LoadingScene", "Lvl_01");
        _savingManagement.SetString("LoadingScene", "Menu");
        _savingManagement.SetInt("firstLaunch", 1);
        _savingManagement.SetFloat("Sound", 0.5f);
        _savingManagement.SetFloat("Music", 0.5f);
        _savingManagement.SetInt("SoundOnOff", 1);
#if !UNITY_WEBGL
        _savingManagement.SetString("lang", "ru");
#endif
        //Debug.Log("SettingParameters - зашли");
    }

    private void SettingParametersPlayer()
    {

    }

    private void FillParameters()  //Параметры заполнения
    {

    }

    private void SettingParametersEnemy()
    {

    }
    public void StartOver()
    {
        SettingParameters();
        SettingParametersEnemy();
        SettingParametersPlayer();
    }
    
}
