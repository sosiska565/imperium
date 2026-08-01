using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class CanvasLayer : Godot.CanvasLayer
{
    private ResourceManager _resourceManager;
    private Label _woodCountLabel;
    private Label _ironCountLabel;

    public override void _Ready()
    {
        _resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
        _woodCountLabel = GetNode<Label>("Control/HBoxContainer/wood_counter");
        _ironCountLabel = GetNode<Label>("Control/HBoxContainer/iron_counter");

        _resourceManager.ResourcesChanged += UpdateResourceLabels;

        UpdateResourceLabels();
    }

    public override void _Process(double delta)
    {
        HashSet<Team> activeTeams = new HashSet<Team>();

        foreach (Node node in GetTree().GetNodesInGroup(Group.Tower.ToString()))
        {
            if (node is Tower tower && GodotObject.IsInstanceValid(tower))
            {
                activeTeams.Add(tower.team);
            }
        }

        if (activeTeams.Count == 1)
        {
            Team winningTeam = activeTeams.First();
            PanelContainer panelContainer = GetNode<PanelContainer>("Control/PanelContainer");
            Label label = GetNode<Label>("Control/PanelContainer/VBoxContainer/Label");
            Global global = GetNode<Global>("/root/Global");
            panelContainer.Visible = true;
            GetTree().Paused = true;
            
            if (global.team == winningTeam)
            {
                label.Text = "You win!";
            }
            else
            {
                label.Text = "You lose!";
            }
        }

        base._Process(delta);
    }

    private void UpdateResourceLabels()
    {
        if (_woodCountLabel != null && _ironCountLabel != null && _resourceManager != null)
        {
            _woodCountLabel.Text = _resourceManager.GetResource(Item.Wood).ToString();
            _ironCountLabel.Text = _resourceManager.GetResource(Item.Iron).ToString();
        }
    }

    public override void _ExitTree()
    {
        ResourceManager resourceManager = GetNode<ResourceManager>("/root/ResourceManager");
        if (GodotObject.IsInstanceValid(resourceManager))
        {
            resourceManager.ResourcesChanged -= UpdateResourceLabels;
        }
        base._ExitTree();
    }
}
