using Godot;
using System;

[GlobalClass]
public partial class VoidEventHandler : Resource
{
    public event Action OnEventRaised;

    public void RaiseEvent()
    {
        OnEventRaised?.Invoke();
    }
}
