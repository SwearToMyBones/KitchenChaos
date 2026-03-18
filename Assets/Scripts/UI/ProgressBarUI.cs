using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] private GameObject hasProgressGameObject;
    [SerializeField] private Image barImage;

    private IHasProgress hasProgress;

    private void Start()
    {
        hasProgress = hasProgressGameObject.GetComponent<IHasProgress>();
        if(hasProgress == null)
        {
            Debug.LogError("Game Object" + hasProgressGameObject + "does not have a component that implements IHasProgress！");
        }

        hasProgress.OnProgressedChanged += HasProgress_OnProgressedChanged;
        barImage.fillAmount = 0f;

        Hide();
    }

    private void HasProgress_OnProgressedChanged(object sender, IHasProgress.OnProgressedChangedEventArgs e)
    {
        barImage.fillAmount = e.progressedNormalized;

        if (e.progressedNormalized == 0f || e.progressedNormalized == 1f) 
        {
            Hide();
        }
        else
        {
            Show(); 
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
