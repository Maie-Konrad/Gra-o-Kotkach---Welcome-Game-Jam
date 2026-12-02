using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextGenerator : MonoBehaviour
{
    public static Action<TextMeshProUGUI, string, float> OnGenerateText;

    private Dictionary<TextMeshProUGUI, Coroutine> activeCoroutines = new Dictionary<TextMeshProUGUI, Coroutine>();

    [SerializeField]AudioSource auudiosourse;
    private void OnEnable()
    {
        OnGenerateText += StartTyping;
    }

    private void OnDisable()
    {
        OnGenerateText -= StartTyping;
        StopAllTyping();
    }

    public void StartTyping(TextMeshProUGUI TMPtext, string text, float speed)
    {
        if (TMPtext == null)
        {
            Debug.LogError("TMPtext is NULL!");
            return;
        }

        if (string.IsNullOrEmpty(text))
            return;

        StopTyping(TMPtext);

        Coroutine coroutine = StartCoroutine(TypeText(TMPtext, text, speed));
        activeCoroutines[TMPtext] = coroutine;
    }

    private IEnumerator TypeText(TextMeshProUGUI TMPtext, string text, float speed)
    {
        TMPtext.text = "";

        foreach (char c in text)
        {
          
            if (TMPtext == null)
                yield break;
            if (c == '|')
            {
                yield return new WaitForSeconds(0.2f);
                continue;
            }
            TMPtext.text += c;
            
            yield return new WaitForSeconds(speed);
            //SoundMenager.PlaySound(soundManager.SoundType.KillerFishTalk, auudiosourse);
        }

        
        activeCoroutines.Remove(TMPtext);
    }

    private void StopTyping(TextMeshProUGUI TMPtext)
    {
        if (activeCoroutines.TryGetValue(TMPtext, out Coroutine coroutine))
        {
            StopCoroutine(coroutine);
            activeCoroutines.Remove(TMPtext);
        }
    }

    private void StopAllTyping()
    {
        foreach (var coroutine in activeCoroutines.Values)
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }

        activeCoroutines.Clear();
    }
}