using System;

public interface IGestureProvider
{
    event Action OnFireballGesture;
    event Action OnIceShardGesture;
}