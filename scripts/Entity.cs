using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

public partial class Entity : Node2D
{
    [Export] public int health = 100;
    [Export] public int damage = 0;
    [Export] public float attackSpeed = 0;
    [Export] public float speed = 0;
    [Export] public Team team;
    [Export] public bool friendly = true;
    [Export] public bool isStatic = false;
    [Export] public CharacterBody2D body;
    public List<Group> groups = new List<Group>{Group.Entity};
    public List<Entity> friends = new List<Entity>();
    public Dictionary<Item, int> price = new Dictionary<Item, int>();

    public override void _Ready()
    {
        ProgressBar progressBar = GetNode<ProgressBar>("CharacterBody2D/ProgressBar");
        progressBar.MaxValue = health;
        progressBar.Value = health;

        foreach (Group group in groups)
        {
            AddToGroup(group.ToString());
        }
        
        body = GetNode<CharacterBody2D>("CharacterBody2D");

        ColorRect teamRect = GetNode<ColorRect>("CharacterBody2D/ColorRect");
        teamRect.Color = Color.FromString(team.ToString().ToLower(), Colors.Transparent);
    }

    public virtual void TakeDamage(int count)
    {
        ProgressBar progressBar = GetNode<ProgressBar>("CharacterBody2D/ProgressBar");
        progressBar.Value -= count;
        health -= count;
    
        if (health <= 0)
        {
           QueueFree();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!isStatic)
        {
            body.MoveAndSlide();
        }
        else
        {
            body.Velocity = Vector2.Zero;
        }
        base._PhysicsProcess(delta);
    }
}
