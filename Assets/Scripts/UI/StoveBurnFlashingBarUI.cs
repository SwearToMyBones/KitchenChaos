using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveBurnFlashingBarUI : MonoBehaviour
{
    private const string IS_FLASHING = "IsFlashing";

    [SerializeField] StoveCounter stoveCounter;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        stoveCounter.OnProgressedChanged += StoveCounter_OnProgressedChanged;

        animator.SetBool(IS_FLASHING, false);
    }

    private void StoveCounter_OnProgressedChanged(object sender, IHasProgress.OnProgressedChangedEventArgs e)
    {
        float burnShowProgressAmount = .5f;
        bool show = stoveCounter.IsFried() && e.progressedNormalized >= burnShowProgressAmount;

        animator.SetBool(IS_FLASHING, show);
      
    }


   
}
