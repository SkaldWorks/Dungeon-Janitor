
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text speakerText;
    public Image speakerPortrait;
    public TMP_Text dialogueText;

    [Header("Dialogue Audio")]
    public AudioSource voiceSource;

    private NPCDialogue currentNPC;
    private NPCDialogue.DialogueLine[] activeLines;
    private int currentLineIndex;

    private void Awake()
    {
        dialoguePanel.SetActive(false);
    }

    public bool IsDialogueActiveFor(NPCDialogue npc)
    {
        return currentNPC == npc;
    }

    public void StartDialogue(NPCDialogue npc)
    {
        EndDialogue();

        // Choose dialogue based on whether the FIRST dialogue has finished.
        activeLines = npc.firstDialogueFinished
            ? npc.repeatingLine
            : npc.lines;

        if (activeLines == null || activeLines.Length == 0)
        {
            Debug.LogWarning("No dialogue lines assigned for " + npc.speakerName, npc);
            return;
        }

        currentNPC = npc;
        currentLineIndex = 0;

        dialoguePanel.SetActive(true);
        ShowLine();
    }

    public void NextLine(NPCDialogue npc)
    {
        if (currentNPC != npc)
            return;

        NPCDialogue.DialogueLine line = activeLines[currentLineIndex];

        if (line != null)
            line.onLineFinished.Invoke();

        if (currentNPC != npc)
            return;

        currentLineIndex++;

        if (currentLineIndex >= activeLines.Length)
        {
            // Only mark the first dialogue as finished if it was the main dialogue.
            if (!npc.firstDialogueFinished)
                npc.firstDialogueFinished = true;

            EndDialogue();
            return;
        }

        ShowLine();
    }

    public void EndDialogue(NPCDialogue npc)
    {
        if (currentNPC == npc)
            EndDialogue();
    }

    private void EndDialogue()
    {
        if (voiceSource != null)
            voiceSource.Stop();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        currentNPC = null;
        activeLines = null;
        currentLineIndex = 0;
    }

    private void ShowLine()
    {
        NPCDialogue.DialogueLine line = activeLines[currentLineIndex];

        if (line == null)
        {
            EndDialogue();
            return;
        }

        speakerText.text = string.IsNullOrWhiteSpace(line.speaker)
            ? currentNPC.speakerName
            : line.speaker;

        if (speakerPortrait != null)
        {
            speakerPortrait.sprite = currentNPC.portrait;
            speakerPortrait.enabled = currentNPC.portrait != null;
        }

        dialogueText.text = line.text;

        if (voiceSource != null)
        {
            voiceSource.Stop();
            voiceSource.clip = line.voiceLine;

            if (line.voiceLine != null)
                voiceSource.Play();
        }
    }
}
