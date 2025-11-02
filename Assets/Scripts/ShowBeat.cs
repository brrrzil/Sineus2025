using System.Collections;
using UnityEngine;

public class ShowBeat : MonoBehaviour
{
    [SerializeField] GameObject RSAnim;
    [SerializeField] private float stepDelay;
    [SerializeField] private float startDelay;
    [SerializeField] private float setActiveDelay;

    void Start()
    {
        StartCoroutine(DelayPlayAnim());
    }

    IEnumerator PlayAnim()
    {
        RSAnim.SetActive(true);
        yield return new WaitForSeconds(setActiveDelay);
        RSAnim.SetActive(false);
        yield return new WaitForSeconds(stepDelay);
        StartCoroutine(PlayAnim());
    }

    IEnumerator DelayPlayAnim()
    {
        yield return new WaitForSeconds(startDelay);
        StartCoroutine(PlayAnim());
    }
}