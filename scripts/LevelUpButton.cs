using Godot;
using System;
using System.Collections.Generic;

public partial class LevelUpButton : TextureButton
{
    [Export] public string entity;

    private Dictionary<string ,Dictionary<Item, int>> price = new Dictionary<string, Dictionary<Item, int>>
    {
        {
            "forester", new Dictionary<Item, int> 
            {
                { Item.Wood, 100 },
                { Item.Iron, 30 },
            } 
        },
        {
            "miner", new Dictionary<Item, int> 
            {
                { Item.Wood, 150 },
                { Item.Iron, 45 },
            } 
        },
        {
            "swordsman", new Dictionary<Item, int> 
            {
                { Item.Wood, 150 },
                { Item.Iron, 60 },
            } 
        }
    };

    public override void _Ready()
    {
        Pressed += OnPressed;
        base._Ready();
    }

    private void OnPressed()
    {
        if (entity == null) return;

        ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");

        Dictionary<Item, int> p = price[entity];
        if (p == null) return;

        foreach (KeyValuePair<Item, int> pair in p)
        {
            Item item = pair.Key;
            int price = pair.Value;
            int currentResource = resourceManager.GetResource(item);

            if (currentResource < price) return;
        }

        foreach (KeyValuePair<Item, int> pair in p)
        {
            Item item = pair.Key;
            int price = pair.Value;
            int currentResource = resourceManager.GetResource(item);

            resourceManager.AddResource(item, -price);
        }

        switch (entity)
        {
            case "forester":
                Forester.factor += 0.1f;
                Forester.level++;
                break;
            case "miner":
                Miner.factor += 0.1f;
                Miner.level++;
                break;
            case "swordsman":
                Swordsman.factor += 0.1f;
                Swordsman.level++;
                break;
            default:
                break;
        }
    }
}
