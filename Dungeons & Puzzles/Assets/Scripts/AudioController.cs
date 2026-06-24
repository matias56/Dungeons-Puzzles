using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{

    

    
    

    [SerializeField] private Slider volSlider = null;

    

    [SerializeField] private AudioMixer audioM;
    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.HasKey("volumeValue"))
        {
            LoadValues();
        }
        else
        {
            SaveVolumeButton();
        }
        
        
        
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }

   

   

    public void SaveVolumeButton()
    {
        float volumeValue = volSlider.value;
        audioM.SetFloat("music", Mathf.Log10(volumeValue) * 20);
        PlayerPrefs.SetFloat("volumeValue", volumeValue);
    }

    void LoadValues()
    {
        float volumeValue= PlayerPrefs.GetFloat("volumeValue");
        volSlider.value = volumeValue;
       

        SaveVolumeButton();

    }
}
