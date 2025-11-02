using UnityEngine;
using TMPro;

public class StoryTaleScript : MonoBehaviour
{
    [SerializeField] private TMP_Text sourceStory;
    [SerializeField] private TMP_Text resultStory;
    [SerializeField] private TMP_Text resultRandomText;

    private static string sourceStoryText;
    public static string SourceStoryText {  get { return sourceStoryText; } set { sourceStoryText = value; } }

    private static string resultStoryText;
    public static string ResultStoryText { get { return resultStoryText; } set { resultStoryText = value; } }

    private static int lettersCount;
    public static int LettersCount { get { return lettersCount; } }

    void Start()
    {
        sourceStoryText = sourceStory.text;
        lettersCount = sourceStory.text.Length;
        sourceStory.text = string.Empty;
    }

    private void Update()
    {
        resultStory.text = resultStoryText;
        resultRandomText.text = resultStoryText;
    }
}