using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Sound : MonoBehaviour
{
    private SavingManagement _savingManagement;
    private Coroutine _initialSettings;

    [SerializeField] private GameObject _soundOn;
    [SerializeField] private GameObject _soundOff;
    [SerializeField] private AudioSource _audioSourceSound, _audioSourceMusic;
    [SerializeField] private Slider _sliderSound, _sliderMusic;
    private float _audioVolumeSound, _audioVolumeMusic;
    private int _soundOnOff;
    //private bool _butOnOff;
    private WaitForSeconds _ws = new WaitForSeconds(0.1f);
    void Start()
    {
        _initialSettings = StartCoroutine(InitialSettings());     
    }

    private IEnumerator InitialSettings()
    {
        //yield return _ws;
        //_savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
        //if (_savingManagement == null)
        //{
        //    _initialSettings = StartCoroutine(InitialSettings());
        //}
        //else
        //{
        //    _audioVolumeSound = _savingManagement.GetFloat("Sound");  //MusicVolume
        //    _audioVolumeMusic = _savingManagement.GetFloat("Music"); //MusicVolume
        //    _soundOnOff = _savingManagement.GetInt("SoundOnOff");
        //    if (_soundOnOff == 1)
        //    {
        //        _soundOn.SetActive(true);
        //        _soundOff.SetActive(false);
        //        _sliderSound.value = (int)(_audioVolumeSound * 10);
        //        _audioSourceSound.volume = _audioVolumeSound;

        //        _sliderMusic.value = (int)(_audioVolumeMusic * 10);
        //        _audioSourceMusic.volume = _audioVolumeMusic;
        //    }
        //    else
        //    {
        //        _soundOn.SetActive(false);
        //        _soundOff.SetActive(true);
        //        _sliderSound.value = 0;
        //        _audioSourceSound.volume = 0;
        //        _sliderMusic.value = 0;
        //        _audioSourceMusic.volume = 0;
        //    }
        //    yield break;
        //}

        if (_savingManagement == null)
            _savingManagement = GameObject.Find("SavingManagement").GetComponent<SavingManagement>();
        if (_savingManagement != null)
        {
            _audioVolumeSound = _savingManagement.GetFloat("Sound");  //MusicVolume
            _audioVolumeMusic = _savingManagement.GetFloat("Music"); //MusicVolume
            _soundOnOff = _savingManagement.GetInt("SoundOnOff");
            if (_soundOnOff == 1)
            {
                _soundOn.SetActive(true);
                _soundOff.SetActive(false);
                _sliderSound.value = (int)(_audioVolumeSound * 10);
                _audioSourceSound.volume = _audioVolumeSound;

                _sliderMusic.value = (int)(_audioVolumeMusic * 10);
                _audioSourceMusic.volume = _audioVolumeMusic;
            }
            else
            {
                _soundOn.SetActive(false);
                _soundOff.SetActive(true);
                _sliderSound.value = 0;
                _audioSourceSound.volume = 0;
                _sliderMusic.value = 0;
                _audioSourceMusic.volume = 0;
            }
            yield break;
        }
        else
        {
            yield return null;
        }

    }

    public void PauseSound()
    {
        _audioSourceSound.volume = 0;
        _audioSourceMusic.volume = 0;
    }

    public void Slider_SetSound(float vol)
    {
        vol = vol * 0.1f;
        _audioSourceSound.volume = vol;
        _savingManagement.SetFloat("Sound", vol);
        if (vol > 0)
        {
            _soundOn.SetActive(true);
            _soundOff.SetActive(false);
            _savingManagement.SetInt("SoundOnOff", 1);
        }
        else if (vol == 0 && _audioSourceMusic.volume == 0f)
        {
            _soundOn.SetActive(false);
            _soundOff.SetActive(true);
            _savingManagement.SetInt("SoundOnOff", 0);
        }
    }

    public void Slider_SetMusic(float vol)
    {
        vol = vol * 0.1f;
        _audioSourceMusic.volume = vol;
        _savingManagement.SetFloat("Music", vol);
        if (vol > 0)
        {
            _soundOn.SetActive(true);
            _soundOff.SetActive(false);
            _savingManagement.SetInt("SoundOnOff", 1);
        }
        else if (vol == 0 && _audioSourceSound.volume == 0f)
        {
            _soundOn.SetActive(false);
            _soundOff.SetActive(true);
            _savingManagement.SetInt("SoundOnOff", 0);
        }
    }

    public void But_SoundOnOff(int soundOnOff)
    {
       

        if (soundOnOff == 1)
        {
            _audioVolumeMusic = _savingManagement.GetFloat("Music");
            _sliderMusic.value = (int)(_audioVolumeMusic * 10);
            _audioSourceMusic.volume = _audioVolumeMusic;

            _audioVolumeSound = _savingManagement.GetFloat("Sound");
            _sliderSound.value = (int)(_audioVolumeSound * 10);
            _audioSourceSound.volume = _audioVolumeSound;

            _soundOn.SetActive(true);
            _soundOff.SetActive(false);

        }
        else
        {
            Debug.Log("Music " + _savingManagement.GetFloat("Music"));
            Debug.Log("Sound " + _savingManagement.GetFloat("Sound"));
            _soundOn.SetActive(false);
            _soundOff.SetActive(true);
            //_sliderSound.value = 0;
            _audioSourceSound.volume = 0;
            //_sliderMusic.value = 0;
            _audioSourceMusic.volume = 0;
            Debug.Log("Music " + _savingManagement.GetFloat("Music"));
            Debug.Log("Sound " + _savingManagement.GetFloat("Sound"));
        }

        _savingManagement.SetInt("SoundOnOff", soundOnOff);

    }
}
