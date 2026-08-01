using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Godot;
using System.Linq;

public partial class Soldier : Entity
{
    public List<Group> targetEntities = new List<Group>();
    public AnimatedSprite2D animatedSprite;

    private HashSet<Entity> _targetsInZone = new HashSet<Entity>();

    public override void _Ready()
    {
        groups.Add(Group.Soldier);
        base._Ready();
    }

    public Entity GetCloseEntity(List<Group> targets)
    {
        float minDistance = float.MaxValue;
        Entity targetEnemy = null;

        foreach (Group group in targets)
        {
            foreach (Node node in GetTree().GetNodesInGroup(group.ToString()))
            {
                if (node is Entity en)
                {
                    if (en == this) continue; 
                    if (en.team == team) continue;
                    float distance = body.GlobalPosition.DistanceTo(en.body.GlobalPosition);

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        targetEnemy = en;
                    }
                }
            }   
        }

        return targetEnemy;
    }

    public async Task DamageEntity(Entity entity)
    {
        body.Velocity = Vector2.Zero;
        await Task.Delay((int)(attackSpeed * 1000));

        if (GodotObject.IsInstanceValid(entity))
        {
            entity.TakeDamage(damage);
        } 
    }

    public async void EnteredHandler(Node2D node)
    {
        if (node.GetParent() is Entity entity)
        {
            if (entity == this || node == this.body) return;
            if (entity.team == team) return;

            if (entity.groups.Any(g => targetEntities.Contains(g)))
            {
                _targetsInZone.Add(entity);

                if (_targetsInZone.Count > 1) return;

                SetPhysicsProcess(false);
                SetProcess(false);

                while (GodotObject.IsInstanceValid(this) && _targetsInZone.Count > 0)
                {
                    _targetsInZone.RemoveWhere(e => !GodotObject.IsInstanceValid(e) || e.health <= 0);

                    Entity currentTarget = _targetsInZone.FirstOrDefault();
                    if (currentTarget == null) break;

                    if (GodotObject.IsInstanceValid(animatedSprite))
                    {
                        animatedSprite.Play("attack");
                    }

                    await DamageEntity(currentTarget);
                }

                if (!GodotObject.IsInstanceValid(this)) return;

                if (GodotObject.IsInstanceValid(animatedSprite)) 
                {
                    animatedSprite.Play("idle");
                }

                SetPhysicsProcess(true);
                SetProcess(true);
            }
        }
    }

    public void ExitedHandler(Node2D node)
    {
        if (node.GetParent() is Entity entity)
        {
            _targetsInZone.Remove(entity);
        }
    }
}