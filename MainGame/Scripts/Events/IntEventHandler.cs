using Godot;
using System;

[GlobalClass]
public partial class IntEventHandler : Resource
{
    public event Action<int> OnEventRaised;

    public void EventRaised(int value)
    {
        OnEventRaised?.Invoke(value);
    }
}
