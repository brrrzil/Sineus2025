using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MovingLetterScript : MonoBehaviour
{
    [SerializeField] TMP_Text letter;
    [SerializeField] private float speed;
    [SerializeField] private Color[] colors;

    private string charString;
    public string CharString { get { return charString.ToUpper(); } }
    private string sourceStoryTextTemp;

    private bool isCurrentLetter;
    public bool IsCurrentLetter { get { return isCurrentLetter; } }
    private bool inTime;
    public bool InTime { get {  return inTime; } }

    private static bool isLettersLeft = true;
    public static bool IsLettersLeft { get { return isLettersLeft; } }

    Transform endPosition;
        
    void Start()
    {
        letter.text = StoryText();
        endPosition = MovingLetterCreator.EndPosition;
        GetComponent<SpriteRenderer>().color = RandomColor();
        sourceStoryTextTemp = StoryTaleScript.SourceStoryText;
    }

    private Color RandomColor()
    {
        System.Random rand = new System.Random();
        int r = rand.Next(0, colors.Length);
        return colors[r];
    }

    private void Update()
    {
        StartMovingLetter();    
    }

    private void StartMovingLetter()
    {
        gameObject.transform.position = Vector3.Lerp(transform.position, endPosition.position, speed*Time.deltaTime);
    }    
       
    /// <summary>
    /// Возвращает остаточную строку и объявляет текущий символ
    /// </summary>
    /// <returns></returns>
    private string StoryText()
    {
        string story = StoryTaleScript.SourceStoryText;
        StoryTaleScript.SourceStoryText = string.Empty;

        // Создали список всех букв в предложении
        List<char> storyChars = new List<char>();
        
        foreach (var s in story) storyChars.Add(s);
        
        // Вибираем рандомную букву из предложения
        if (storyChars.Count > 0)
        {
            //Debug.Log(storyChars.Count);
            if (storyChars.Count > 1) isLettersLeft = true; // В предложении остались буквы
            else
            {
                isLettersLeft = false;                
                StartCoroutine(LettersRunOut());
            }

            System.Random random = new System.Random();
            char letter = storyChars[random.Next(0, storyChars.Count)];
            storyChars.Remove(letter); // Удалили использованную букву из списка

            // Возвращаем значения из списка в строку
            foreach (var s in storyChars) StoryTaleScript.SourceStoryText += s;

            // Обновляем букву
            charString = letter.ToString();
        }

        return charString;
    }

    private IEnumerator LettersRunOut()
    {
        yield return new WaitForSeconds(2);
        OnLettersRunOut?.Invoke();
    }

    public string GetLetter()
    {
        return charString;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Activator")
        {
            isCurrentLetter = true;
            InputScript.SetActiveLetter(this);
        }

        if (collision.name == "RedSquare")
        {
            inTime = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name == "Activator")
        {
            isCurrentLetter = false;
        }

        if (collision.name == "RedSquare")
        {
            inTime = false;
        }
    }

    public static event Action OnLettersRunOut;
}