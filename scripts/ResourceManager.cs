using Godot;
using System.Collections.Generic;

public partial class ResourceManager : Node
{
    [Signal] public delegate void ResourcesChangedEventHandler();

    private Dictionary<Item, int> _wallet = new Dictionary<Item, int>
    {
        { Item.Wood, 0 },
        { Item.Iron, 0 }
    };

    public void AddResource(Item item, int amount)
    {
        if (_wallet.ContainsKey(item))
        {
            _wallet[item] += amount; 
            
            EmitSignal(SignalName.ResourcesChanged);
        }
    }

    public void ResetResources()
    {
        foreach (Item key in _wallet.Keys)
        {
            _wallet[key] = 0;
        }
        EmitSignal(SignalName.ResourcesChanged);
    }

    public void SetResource(Item item, int amount)
    {
        if (_wallet.ContainsKey(item))
        {
            _wallet[item] = amount; 
            
            EmitSignal(SignalName.ResourcesChanged);
        }
    }

    public int GetResource(Item item)
    {
        return _wallet.ContainsKey(item) ? _wallet[item] : 0;
    }
}
