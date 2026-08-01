using Godot;
using System;

public partial class ForesterHouse : SpawnerEntity
{
    public override void _Ready()
    {
        health = 150;
        damage = 0;
        attackSpeed = 0;
        speed = 0;
        friendly = true;
        groups.Add(Group.Spawner);
        price.Add(Item.Wood, 200);

        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (scene == null || isSpawning)
        {
            return;
        }

        Node node = scene.InstantiateOrNull<Node>();
        if (node == null) return;

        if (node is Entity entity)
        {
            entity.team = team;
            _ = SpawnEntity(entity);
        }
        else
        {
            node.QueueFree();
        }
    }
}