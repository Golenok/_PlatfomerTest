using UnityEngine;

public class Test : MonoBehaviour
{
    private SavingManagement _savingManagement;
    private float _audioVolumeSound, _audioVolumeMusic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Sound " + _savingManagement.GetFloat("Sound"));
        //Debug.Log("Music " + _savingManagement.GetFloat("Music"));
    }
}
