using System.Collections;
using UnityEngine;
using TMPro;

public class MovingLetterCreator : MonoBehaviour
{
    [SerializeField] GameObject letterPrefab;
    [SerializeField] private float delay;
    [SerializeField] private float startDelay;
    [SerializeField] private Transform endPosition;
    [SerializeField] private Transform newEndPosition;

    public static Transform EndPosition, NewEndPosition;

    void Start()
    {
        StartCoroutine(StartDelay());
        EndPosition = endPosition;
        NewEndPosition = newEndPosition;
    }

    private IEnumerator CreateLetter()
    {        
        if (MovingLetterScript.IsLettersLeft)
        {
            Instantiate(letterPrefab, gameObject.transform.position, new Quaternion());
            yield return new WaitForSeconds(delay);
            StartCoroutine(CreateLetter());
        }
    }

    private IEnumerator StartDelay()
    {
        yield return new WaitForSeconds(startDelay);
        StartCoroutine(CreateLetter());
    }
}