using Godot;
using System;

public partial class Quit : Button
{
    public override void _Ready()
    {
        Pressed += OnPressed;
        base._Ready();
    }

    private void OnPressed()
    {
        GetTree().Quit();
    }
}
