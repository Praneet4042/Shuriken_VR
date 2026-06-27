using System;
using UnityEngine;

public class HandTrackingGestureProvider : MonoBehaviour, IGestureProvider
{
    public event Action OnFireballGesture;
    public event Action OnIceShardGesture;
    public void NotifyFireballGesture()
    {
        OnFireballGesture?.Invoke();
    }
    public void NotifyIceShardGesture()  // new
    {
        OnIceShardGesture?.Invoke();
    }
}