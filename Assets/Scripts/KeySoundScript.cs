using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeySoundScript : MonoBehaviour
{
    [SerializeField] private AudioClip[] alphabetSounds;

    private string letter;

    private string alphabetString = "ÀÁÂÃÄÅ¨ÆÇÈÉÊËÌÍÎÏĞÑÒÓÔÕÖ×ØÙÚÛÜİŞß";

    void Start()
    {
        InputScript.OnCorrectKey += PlayKeySound;
    }

    private void PlayKeySound()
    {
        int i = 0;

        letter = GetComponent<MovingLetterScript>().CharString;

        foreach (char c in alphabetString)
        {
            i++;
            if (c.ToString() == letter)
            {
                GetComponent<AudioSource>().PlayOneShot(alphabetSounds[i]);
                Debug.Log("i = " + i + "Áóêâà: " + letter);
                break;
            }
        }

    }
}