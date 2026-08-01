using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class World : Node2D
{
    public override void _Ready()
    {
        ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
        resourceManager.ResetResources();

        resourceManager.SetResource(Item.Wood,150);
        base._Ready();
    }
}