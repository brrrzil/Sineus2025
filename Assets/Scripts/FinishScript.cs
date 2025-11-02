using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishScript : MonoBehaviour
{
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject tryAgainPanel;

    [SerializeField] GameObject finalCorrectText;

    //private float koeff = 0.7f;
    //private float total;
    //private float result;
    private float ratio;

    void Start()
    {
        MovingLetterScript.OnLettersRunOut += EndOfLevel;
    }

    private void EndOfLevel()
    {
        // если попаданий много, то Win, если мало, то TryAgain
        ratio = InputScript.Result / StoryTaleScript.LettersCount;

        //if (ratio >= koeff) StartCoroutine(Win());
        //else StartCoroutine(TryAgain());
        // Это правильная версия. Ниже заглушка для презентации с гараньтрованной победой
        StartCoroutine(Win());
    }

    private IEnumerator Win()
    {
        //Debug.Log("Победа!\n Ваш результат: " + ratio.ToString());
        //Debug.Log("Попаданий: " + InputScript.Result + "\nВсего: " + StoryTaleScript.LettersCount);
        yield return new WaitForSeconds(1);
        // Правильный порядок слов();
        //yield return new WaitForSeconds(2);
        winPanel.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        finalCorrectText.SetActive(true);
    }

    private IEnumerator TryAgain()
    {
        Debug.Log("Попробуйте ещё раз\n Ваш результат: " + ratio.ToString());
        Debug.Log("Попаданий: " + InputScript.Result + "\nВсего: " + StoryTaleScript.LettersCount);
        yield return new WaitForSeconds(1);
        tryAgainPanel.SetActive(true);
    }

    //private float Ratio() // 
    //{
    //    result = InputScript.Result;
    //    total = StoryTaleScript.LettersCount;
        
    //    return result / total;
    //}
}