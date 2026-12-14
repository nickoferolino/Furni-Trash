using UnityEngine;
using UnityEngine.UI;

public class FurniTrashIndicator : MonoBehaviour
{
    public Image icon, fill, track;
    public Sprite[] waiting;
    public Sprite working, ready, patient, hourglass, urgent, paused;
    public Sprite blue, green, amber, red;
    bool dots;

    void Update()
    {
        if (dots) icon.sprite = waiting[(int)(Time.unscaledTime * 5f) % waiting.Length];
    }

    void Show(Sprite symbol, Sprite color = null, float amount = 0f)
    {
        dots = false;
        icon.sprite = symbol;
        track.gameObject.SetActive(color != null);
        fill.sprite = color;
        fill.fillAmount = Mathf.Clamp01(amount);
        gameObject.SetActive(true);
    }

    public void ShowWaiting() { Show(waiting[0]); dots = true; }
    public void ShowPaused() { Show(paused); }
    public void ShowReady() { Show(ready); }
    public void Hide() { gameObject.SetActive(false); }

    public void SetProgress(float fraction)
    {
        if (fraction >= 1f) ShowReady();
        else Show(working, blue, fraction);
    }

    public void SetPatience(float remainingFraction)
    {
        if (remainingFraction <= .25f) Show(urgent, red, remainingFraction);
        else if (remainingFraction <= .5f) Show(hourglass, amber, remainingFraction);
        else Show(patient, green, remainingFraction);
    }
}
