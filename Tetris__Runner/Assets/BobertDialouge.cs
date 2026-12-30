using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;
using TMPro;

public class Story
{
    Queue<string> entries = new Queue<string>();

    public Story()
    {
        entries = new Queue<string>();
    }
    public void addEntry(string entry)
    {
        entries.Enqueue(entry);
    }
    public void addEntries(string[] entries__)
    {
        for (int i = 0; i < entries__.Length; i++)
        {
            entries.Enqueue(entries__[i]);
        }
        
    }
    public string Continue()
    {
        return entries.Dequeue();
    }
    public void Clear()
    {
        entries.Clear();
    }

    public bool canContinue => entries.Count == 0 ? false : true;
}

[System.Serializable]
public class LocalizeString_identifiers
{
    public string TableName;
    public string[] Identifiers;
}

public class BobertDialouge : MonoBehaviour
{
    [SerializeField] private float typingSpeed = 0.04f;

    // Start is called before the first frame update
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject continueIcon;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private Animator portraitAnimator;
    [SerializeField] private Animator dialoguePanel_Animator;
    public bool dialogueIsPlaying { get; private set; }

    private bool canContinueToNextLine = true;
    private bool ExitingDialogue = false;

    private Coroutine displayLineCoroutine;
    private Story currentStory = new Story();

    [SerializeField] private LocalizeString_identifiers[] StoryIdentifiers;

    private bool gottenInputPress = false;

    private void Update()
    {
        // return right away if dialogue isn't playing
        if (!dialogueIsPlaying)
        {
            if (Input.GetKeyDown(KeyCode.T)) //debug
            {
                StartCoroutine(EnterDialogueMode(StoryIdentifiers[0]));
            }

            return;
        }

        // handle continuing to the next line in the dialogue when submit is pressed
        if (canContinueToNextLine)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0)) { 
                ContinueStory();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                gottenInputPress = true;
            }
        }
    }

    public IEnumerator EnterDialogueMode(LocalizeString_identifiers ident)
    {
        dialogueText.text = "";
        continueIcon.SetActive(false);
        ExitingDialogue = false;

        dialoguePanel.SetActive(true);

        dialoguePanel_Animator.SetTrigger("Start");
        portraitAnimator.SetTrigger("Idle");

        yield return LoadDialogueStringsToStory(ident);

        dialogueIsPlaying = true;

        yield return new WaitForSeconds(0.8f);

        ContinueStory();
    }

    private IEnumerator ExitDialogueMode()
    {
        ExitingDialogue = true;
        dialoguePanel_Animator.SetTrigger("End");
        dialogueText.text = "";
        continueIcon.SetActive(false);

        yield return new WaitForSeconds(1f);

        
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
    }

    private void ContinueStory()
    {
        if (currentStory.canContinue)
        {
            // set text for the current dialogue line
            if (displayLineCoroutine != null)
            {
                StopCoroutine(displayLineCoroutine);
            }
            string nextLine = currentStory.Continue();

            if (string.IsNullOrEmpty(nextLine)) //handle if we have empty entry
            {
                continueIcon.SetActive(true);
                canContinueToNextLine = true;
                return;
            }

            portraitAnimator.SetTrigger("Talk");

            displayLineCoroutine = StartCoroutine(DisplayLine(nextLine));

        }
        else if(ExitingDialogue == false) //if we're already exiting, do nothing (protect against repeat clicks)
        {
            StartCoroutine(ExitDialogueMode());
        }
    }

    private IEnumerator DisplayLine(string line)
    {
        // set the text to the full line, but set the visible characters to 0
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        // hide items while text is typing
        continueIcon.SetActive(false);

        canContinueToNextLine = false;

        bool isAddingRichTextTag = false;

        // display each letter one at a time
        foreach (char letter in line.ToCharArray())
        {
            // if the submit button is pressed, finish up displaying the line right away
            if (gottenInputPress)
            {
                gottenInputPress = false;
                dialogueText.maxVisibleCharacters = line.Length;
                break;
            }

            // check for rich text tag, if found, add it without waiting
            if (letter == '<' || isAddingRichTextTag)
            {
                isAddingRichTextTag = true;
                if (letter == '>')
                {
                    isAddingRichTextTag = false;
                }
            }
            // if not rich text, add the next letter and wait a small time
            else
            {
                dialogueText.maxVisibleCharacters++;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        // actions to take after the entire line has finished displaying
        continueIcon.SetActive(true);

        canContinueToNextLine = true;

        portraitAnimator.SetTrigger("Idle");
    }

    private IEnumerator LoadDialogueStringsToStory(LocalizeString_identifiers ident)
    {
        // Load the String Table
        var operation = LocalizationSettings.StringDatabase.GetTableAsync(ident.TableName);
        yield return operation;

        if (operation.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("Failed to load dialogue strings!");
            yield break;
        }

        StringTable table = operation.Result;

        currentStory.Clear();

        for (int i = 0; i < ident.Identifiers.Length; i++)
        {
            string sak = table.GetEntry(ident.Identifiers[i]).GetLocalizedString();
            currentStory.addEntry(sak);
        }

        // Retrieve individual entries
        //intro = table.GetEntry("INTRO").GetLocalizedString();
        //intro2 = table.GetEntry("INTRO_2").GetLocalizedString();
        //question = table.GetEntry("QUESTION").GetLocalizedString();
        //goodbye = table.GetEntry("GOODBYE").GetLocalizedString();

        //Debug.Log(intro);
        //Debug.Log(intro2);
        //Debug.Log(question);
        //Debug.Log(goodbye);
    }
}
