using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

public partial class Tower : SpawnerEntity
{
    private List<Group> targetEntities = new List<Group>
    {
        Group.Soldier
    };

    private bool _isAttacking = false;

    public override void _Ready()
    {
        health = 1000;
        damage = 20;
        attackSpeed = 2;
        speed = 0;
        friendly = false;
        groups.Add(Group.Tower);
        isStatic = true;

        Area2D area2D = GetNode<Area2D>("CharacterBody2D/Area2D");
        area2D.BodyEntered += EnteredHandler;

        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (scene == null || isSpawning) return;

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

    private async void EnteredHandler(Node body)
    {
        if (_isAttacking) return;

        Area2D area2D = GetNode<Area2D>("CharacterBody2D/Area2D");
        _isAttacking = true;

        while (GodotObject.IsInstanceValid(this))
        {
            var overlappingBodies = area2D.GetOverlappingBodies();
            
            Soldier currentTarget = null;
            foreach (var b in overlappingBodies)
            {
                if (b.GetParent() is Soldier soldier && soldier.team != team && soldier.health > 0)
                {
                    currentTarget = soldier;
                    break;
                }
            }

            if (currentTarget == null)
            {
                break;
            }

            await Task.Delay((int)(attackSpeed * 1000));

            if (GodotObject.IsInstanceValid(this) && GodotObject.IsInstanceValid(currentTarget) && currentTarget.health > 0)
            {
                currentTarget.TakeDamage(damage);
            }
        }

        _isAttacking = false;
    }
}