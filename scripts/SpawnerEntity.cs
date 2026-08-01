using System.Threading.Tasks;
using Godot;

public partial class SpawnerEntity : Entity
{
    [Export] public PackedScene? scene = null!; 
    [Export] public int cooldownSpawn = 60;

    public bool isSpawning = false;

    public override void _Ready()
    {
        groups.Add(Group.Spawner);

        base._Ready();
    }

    public async Task SpawnEntity(Entity entity)
    {
        isSpawning = true;

        await Task.Delay(cooldownSpawn * 1000);

        if (GodotObject.IsInstanceValid(this) && GodotObject.IsInstanceValid(entity))
        {
            GetParent().AddChild(entity);
            entity.GlobalPosition = GlobalPosition;
        }
        else if (GodotObject.IsInstanceValid(entity))
        {
            entity.QueueFree();
        }

        if (GodotObject.IsInstanceValid(this))
        {
            isSpawning = false;
        }
    }
}