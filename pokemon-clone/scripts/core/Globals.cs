using Game.Core;
using Godot;
using System;

namespace Game.Core
{
    public partial class Globals : Node
    {
        public static Globals Instance { get; private set; }

        [ExportCategory("Gameplay")]
        [Export] public int GRID_SIZE = 16;

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
            Instance = this;
            Logger.Info("Loading Globals ...");
        }

        // Called every frame. 'delta' is the elapsed time since the previous frame.
        public override void _Process(double delta)
        {
        }
    }
}
