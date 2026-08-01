using Godot;
using System;
using System.Collections.Generic;

public partial class BuyEntityButton : TextureButton
{
    [Export] public PackedScene scene;

    public override void _Ready()
    {
        Pressed += OnPressed;
        base._Ready();
    }

    private void OnPressed()
    {
        Global global = GetNode<Global>("/root/Global");
        ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
        Entity entity = scene.InstantiateOrNull<Entity>();
        
        if (entity == null) return;
        if (entity.price == null) return;

        foreach (KeyValuePair<Item, int> pair in entity.price)
        {
            Item item = pair.Key;
            int price = pair.Value;
            int currentResource = resourceManager.GetResource(item);

            if (currentResource < price)
            {
                entity.QueueFree();
                return;
            }
        }

        foreach (KeyValuePair<Item, int> pair in entity.price)
        {
            Item item = pair.Key;
            int price = pair.Value;
            int currentResource = resourceManager.GetResource(item);

            resourceManager.AddResource(item, -price);
        }

        Tower targetTower = null;

        foreach (Tower tower in GetTree().GetNodesInGroup(Group.Tower.ToString()))
        {
            if (tower.team == global.team)
            {
                targetTower = tower;
                break;
            }
        }

        if (targetTower == null) return;

        targetTower.GetParent().AddChild(entity);
        entity.GlobalPosition = targetTower.GlobalPosition;
    }
}