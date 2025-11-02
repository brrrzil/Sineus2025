using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingLetterCreator : MonoBehaviour
{
    [SerializeField] float delay;
    [SerializeField] GameObject letterPrefab;
    private Quaternion letterRotate;

    private void Start()
    {
        StartCoroutine(CreateLetterHex());
        for (int i = 0; i <30;  i++) InstantiateLetterHex();
    }

    private IEnumerator CreateLetterHex()
    {
        InstantiateLetterHex();
        yield return new WaitForSeconds(delay);
        StartCoroutine(CreateLetterHex());
    }

    private void InstantiateLetterHex()
    {
        System.Random random = new System.Random();
        float randomZ = random.Next(0, 360);

        letterRotate = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, randomZ);

        Instantiate(letterPrefab, gameObject.transform.position, letterRotate);        
    }
}