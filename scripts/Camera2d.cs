using Godot;

public partial class Camera2d : Camera2D
{
    [Export] public float speed = 500.0f;
    [Export] public float min_zoom = 1.0f;
    [Export] public float max_zoom = 4.0f;

    public override void _Ready()
    {
        Zoom = new Vector2(3, 3);
        
        TileMapLayer tileMapGround = GetNode<TileMapLayer>("../tile_maps/ground");

        Rect2I usedRect = tileMapGround.GetUsedRect();
        Vector2I tileSize = tileMapGround.TileSet.TileSize;

        LimitLeft = usedRect.Position.X * tileSize.X;
        LimitTop = usedRect.Position.Y * tileSize.Y;
        LimitRight = usedRect.End.X * tileSize.X;
        LimitBottom = usedRect.End.Y * tileSize.Y;

        base._Ready();
    }

    public override void _Process(double delta)
    {
        Vector2 direction = new Vector2();

        if (Input.IsKeyPressed(Key.W)) direction.Y -= 1;
        if (Input.IsKeyPressed(Key.S)) direction.Y += 1;
        if (Input.IsKeyPressed(Key.A)) direction.X -= 1;
        if (Input.IsKeyPressed(Key.D)) direction.X += 1;

        if(direction.Length() > 0)
        {
            direction = direction.Normalized();
        }

        float currentSpeed = Input.IsKeyPressed(Key.Shift) ? speed * 2 : speed;
        Position += direction * currentSpeed * (float)delta;

        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 visibleSize = viewportSize / Zoom;
        float halfWidth = visibleSize.X / 2;
        float halfHeight = visibleSize.Y / 2;

        float clampedX = Mathf.Clamp(Position.X, LimitLeft + halfWidth, LimitRight - halfWidth);
        float clampedY = Mathf.Clamp(Position.Y, LimitTop + halfHeight, LimitBottom - halfHeight);

        Position = new Vector2(clampedX, clampedY);

        base._Process(delta);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.WheelUp && mouseButton.Pressed)
            {
                ChangeZoom(0.1f);
            }
            if (mouseButton.ButtonIndex == MouseButton.WheelDown && mouseButton.Pressed)
            {
                ChangeZoom(-0.1f);
            }
        }

        else if (@event is InputEventPanGesture panGesture)
        {
            ChangeZoom(-panGesture.Delta.Y * 0.05f);
        }
    }

    private void ChangeZoom(float amount)
    {
        float newZoom = Zoom.X + amount;

        newZoom = Mathf.Clamp(newZoom, min_zoom, max_zoom);

        Zoom = new Vector2(newZoom, newZoom);
    }
}
