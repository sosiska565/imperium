using Godot;
using System;

public partial class Iron : Entity
{
    public override void _Ready()
    {
        health = 100;
        damage = 0;
        attackSpeed = 0;
        speed = 0;
        friendly = true;
        isStatic = true;
        groups.Add(Group.Iron);
        team = Team.Entity;
        base._Ready();

        ColorRect teamRect = GetNode<ColorRect>("CharacterBody2D/ColorRect");
        teamRect.Color = Colors.Transparent;
    }

    public override void _ExitTree()
    {
        ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
        resourceManager.AddResource(Item.Iron, 5);
        base._ExitTree();
    }
}
