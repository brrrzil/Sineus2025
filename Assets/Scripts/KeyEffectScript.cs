using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyEffectScript : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particleSystem1;
    [SerializeField] private ParticleSystem _particleSystem2;
    [SerializeField] private ParticleSystem _particleSystem3;

    void Start()
    {
        InputScript.OnCorrectKey += CorrectKey;
        InputScript.OnNearKey += NearKey;
        InputScript.OnWrongKey += WrongKey;
    }

    private void CorrectKey()
    {
        _particleSystem1.Play();
        _particleSystem2.Play();
    }

    private void NearKey()
    {
        _particleSystem1.Play();
    }

    private void WrongKey()
    {
        _particleSystem3.Play();
    }
}