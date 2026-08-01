using Godot;
using System;

public partial class Restart : Button
{
    public override void _Ready()
    {
        Pressed += OnPressed;
        base._Ready();
    }

    private void OnPressed()
    {
        GetTree().Paused = false;
        
        GetTree().ReloadCurrentScene();
    }
}
