using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class InputScript : MonoBehaviour
{
    private static MovingLetterScript activeLetter;

    string activeLetterString;

    private int charNumber;
    private bool isPlayable;
    private bool isCorrect;

    private static int result = 0;
    public static int Result { get { return result; } set { result = value; } }

    private void Awake()
    {
        activeLetter = new MovingLetterScript();
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            UpdateLetter();
            CheckInput();
        }
    }

    public static void SetActiveLetter(MovingLetterScript movingLetterScript)
    {
        activeLetter = movingLetterScript;
        //Debug.Log("Active letter: " + activeLetter.GetLetter());
    }

    private void UpdateLetter()
    {
        activeLetterString = activeLetter.GetLetter().ToUpper();
        isPlayable = activeLetter.IsCurrentLetter;
        isCorrect = activeLetter.InTime;
    }

    private void CheckInput()
    {
        if (activeLetter != null)
        {
            var key = Input.inputString.ToUpper();
            if (key != activeLetter.CharString) PressedWrong(key);
            if (key == activeLetter.CharString && isPlayable && !isCorrect) PressedNear(key);
            if (key == activeLetter.CharString && isPlayable && isCorrect) PressedCorrect(key);
        }
    }

    private void PressedWrong(string letter)
    {
        OnWrongKey?.Invoke();
        //activeLetter.GetComponent<AudioSource>().Play();
    }

    private void PressedNear(string letter)
    {
        result++;
        AddKeyToString(letter);
        OnNearKey?.Invoke();
    }

    private void PressedCorrect(string letter)
    {
        Debug.Log("Pressed correct method");
        result++;
        AddKeyToString(letter);
        OnCorrectKey?.Invoke();
    }

    private void AddKeyToString(string letter)
    {
        StoryTaleScript.ResultStoryText += letter;
    }

    public static event Action OnCorrectKey;
    public static Action OnNearKey;
    public static Action OnWrongKey;
}