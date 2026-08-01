using Godot;
using System.Collections.Generic;

public partial class Spawner : Area2D
{
    [Export] public int MaxEntity = 7;
    [Export] public float Distance = 75f;
    [Export] public int MaxAttempts = 100;
    [Export] public PackedScene EntityScene;
    [Export] public float SpawnDelay = 10.0f;

    private CollisionShape2D _collisionShape;
    private readonly List<Vector2> _spawnedPositions = new();
    private int _currentEntityCount = 0;
    private readonly RandomNumberGenerator _rng = new();
    
    private Timer _spawnTimer;

    public override void _Ready()
    {
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
        _rng.Randomize();

        SetupSpawnTimer();

        CallDeferred(MethodName.FillPool);
    }

    private void SetupSpawnTimer()
    {
        _spawnTimer = new Timer();
        _spawnTimer.WaitTime = SpawnDelay;
        _spawnTimer.OneShot = true;
        _spawnTimer.Timeout += OnSpawnTimerTimeout;
        AddChild(_spawnTimer);
    }

    private void FillPool()
    {
        while (_currentEntityCount < MaxEntity)
        {
            if (!TrySpawnEntity())
            {
                break;
            }
        }
    }

    private bool TrySpawnEntity()
    {
        if (EntityScene == null || _currentEntityCount >= MaxEntity) 
            return false;

        if (!TryGetValidPosition(out Vector2 validGlobalPos))
        {
            return false;
        }

        Node2D newObject = EntityScene.Instantiate<Node2D>();
        newObject.GlobalPosition = validGlobalPos;

        _spawnedPositions.Add(validGlobalPos);
        _currentEntityCount++;

        newObject.TreeExited += () => OnEntityDestroyed(validGlobalPos);

        GetParent().CallDeferred(Node.MethodName.AddChild, newObject);

        return true;
    }

    private void OnEntityDestroyed(Vector2 pos)
    {
        _spawnedPositions.Remove(pos);
        _currentEntityCount--;

        if (_spawnTimer.IsStopped() && _currentEntityCount < MaxEntity)
        {
            if (GodotObject.IsInstanceValid(this) && IsInsideTree())
            {
                _spawnTimer.Start(SpawnDelay);
            }
        }
    }

    private void OnSpawnTimerTimeout()
    {
        if (_currentEntityCount < MaxEntity)
        {
            TrySpawnEntity();
            
            if (_currentEntityCount < MaxEntity)
            {
                _spawnTimer.Start();
            }
        }
    }

    private bool TryGetValidPosition(out Vector2 resultPosition)
    {
        resultPosition = Vector2.Zero;

        if (_collisionShape?.Shape == null)
            return false;

        Shape2D shape = _collisionShape.Shape;

        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector2 localPoint = GetRandomPointInShape(shape);
            Vector2 globalPoint = _collisionShape.ToGlobal(localPoint);

            if (IsPositionValid(globalPoint))
            {
                resultPosition = globalPoint;
                return true;
            }
        }

        return false;
    }

    private bool IsPositionValid(Vector2 candidatePos)
    {
        float minDistanceSquared = Distance * Distance;

        foreach (Vector2 pos in _spawnedPositions)
        {
            if (candidatePos.DistanceSquaredTo(pos) < minDistanceSquared)
            {
                return false;
            }
        }

        return true;
    }

    private Vector2 GetRandomPointInShape(Shape2D shape)
    {
        if (shape is RectangleShape2D rect)
        {
            Vector2 size = rect.Size;
            return new Vector2(
                _rng.RandfRange(-size.X / 2f, size.X / 2f),
                _rng.RandfRange(-size.Y / 2f, size.Y / 2f)
            );
        }
        
        if (shape is CircleShape2D circle)
        {
            float radius = circle.Radius;
            float r = radius * Mathf.Sqrt(_rng.Randf());
            float theta = _rng.RandfRange(0, Mathf.Tau);
            return new Vector2(r * Mathf.Cos(theta), r * Mathf.Sin(theta));
        }

        Rect2 bounds = shape.GetRect();
        return new Vector2(
            _rng.RandfRange(bounds.Position.X, bounds.End.X),
            _rng.RandfRange(bounds.Position.Y, bounds.End.Y)
        );
    }
}