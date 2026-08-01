using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class Forester : Soldier
{
    static public float factor = 1f;
    static public int level = 1;

    public Forester()
    {
        price = new Dictionary<Item, int>
        {
            {Item.Wood, 50}
        };
    }

    public override void _Ready()
    {
        health = 50;
        damage = 15;
        attackSpeed = 1;
        speed = 50;
        friendly = false;
        groups.Add(Group.Forester);

        Area2D area2d = GetNode<Area2D>("CharacterBody2D/Area2D");
        area2d.BodyEntered += EnteredHandler;
        area2d.BodyExited += ExitedHandler;

        targetEntities = new List<Group>
        {
            Group.Tree
        };

        animatedSprite = GetNode<AnimatedSprite2D>("CharacterBody2D/AnimatedSprite2D");
        animatedSprite.SpriteFrames.SetAnimationSpeed("attack", animatedSprite.SpriteFrames.GetFrameCount("attack") / attackSpeed);

        health = (int)(health * factor);
        damage = (int)(damage * factor);
        speed = (int)(speed * factor);

        Label label = GetNodeOrNull<Label>("CharacterBody2D/Label");
        if (label != null) label.Text = level.ToString();

        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (body.Velocity == Vector2.Zero)
        { 
            animatedSprite.Play("idle");
        }
        else if (body.Velocity < Vector2.Zero)
        {
            animatedSprite.FlipH = true;
            animatedSprite.Play("walk");
        }
        else if (body.Velocity > Vector2.Zero)
        {
            animatedSprite.FlipH = false;
            animatedSprite.Play("walk");
        }

        Entity targetEntity = GetCloseEntity(targetEntities);

        if (targetEntity == null)
        {
            body.Velocity = Vector2.Zero;
            return;
        }

        Vector2 direction = body.GlobalPosition.DirectionTo(targetEntity.body.GlobalPosition);
        body.Velocity = direction * speed;

        base._PhysicsProcess(delta);
    }
}
