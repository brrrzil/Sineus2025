using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class FallingLetterScript : MonoBehaviour
{
    private string alphabetString = "ÀÁÂÃÄÅ¨ÆÇÈÉÊËÌÍÎÏĞÑÒÓÔÕÖ×ØÙÚÛÜİŞß";
    private List<string> alphabetList;

    [SerializeField] TMP_Text letter;
    [SerializeField] private Color[] colors;

    void Start()
    {
        alphabetList = new List<string>();
        alphabetList = GetAlphabet();
        letter.text = GetLetter();
        GetComponent<SpriteRenderer>().color = RandomColor();
        StartCoroutine(ChanceToDestroy());
    }

    private Color RandomColor()
    {
        System.Random rand = new System.Random();
        int r = rand.Next(0, colors.Length);
        return colors[r];
    }

    private List<string> GetAlphabet()
    {
        foreach (char s in alphabetString)
        {
            alphabetList.Add(s.ToString());
        }
        return alphabetList;
    }

    public string GetLetter()
    {
        string c;
        System.Random r = new System.Random();

        c = alphabetList[r.Next(alphabetList.Count)];
        return c;
    }

    private IEnumerator ChanceToDestroy()
    {
        System.Random random = new System.Random();
        if (random.Next(-12, 2) > 0) Destroy(gameObject);
        yield return new WaitForSeconds(1);
        StartCoroutine(ChanceToDestroy());
    }
}