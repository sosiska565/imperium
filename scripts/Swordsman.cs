using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Swordsman : Soldier
{
    static public float factor = 1f;
    static public int level = 1;

    public Swordsman()
    {
        price = new Dictionary<Item, int>
        {
            {Item.Wood, 50},
            {Item.Iron, 30}
        };
    }

    public override void _Ready()
    {
        health = 75;
        damage = 15;
        attackSpeed = 1;
        speed = 55;
        friendly = false;

        groups.Add(Group.Swordsman);

        Area2D area2d = GetNode<Area2D>("CharacterBody2D/Area2D");
        area2d.BodyEntered += EnteredHandler;
        area2d.BodyExited += ExitedHandler;

        animatedSprite = GetNode<AnimatedSprite2D>("CharacterBody2D/AnimatedSprite2D");
        animatedSprite.SpriteFrames.SetAnimationSpeed("attack", animatedSprite.SpriteFrames.GetFrameCount("attack") / attackSpeed);

        targetEntities = new List<Group>
        {
            Group.Spawner,
            Group.Swordsman,
        };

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

        Entity entity = GetCloseEntity(targetEntities);

        if (entity == null)
        {
            body.Velocity = Vector2.Zero;
            return;
        }

        Vector2 direction = body.GlobalPosition.DirectionTo(entity.body.GlobalPosition);
        body.Velocity = direction * speed;

        base._PhysicsProcess(delta);
    }

    public override void _ExitTree()
    {
        Global global = GetNode<Global>("/root/Global");

        if (global.team != team)
        {
            ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
            resourceManager.AddResource(Item.Wood, 10);
        }
        base._ExitTree();
    }
}