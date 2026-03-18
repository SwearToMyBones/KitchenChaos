using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasProgress 
{
    public event EventHandler<OnProgressedChangedEventArgs> OnProgressedChanged;

    public class OnProgressedChangedEventArgs : EventArgs
    {
        public float progressedNormalized;
    }
}
