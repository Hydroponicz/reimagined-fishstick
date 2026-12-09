using Godot;

namespace AsteroidFactory.Player;

/// <summary>
/// First-person player. The owning peer simulates movement and streams its pose to
/// the others, who just smooth toward it. Asteroid gravity is low, so jumps are floaty.
/// </summary>
public partial class Player : CharacterBody3D
{
    public const float WalkSpeed = 6f;
    public const float JumpVelocity = 4.5f;
    public const float Gravity = 4f; // Earth is 9.8. Low-g feels "asteroid" and is fun.
    public const float MouseSensitivity = 0.0025f;
    private const float EyeHeight = 1.6f;
    private const double SendInterval = 1.0 / 20.0;

    public Camera3D Camera { get; private set; } = null!;
    public bool IsLocal => IsMultiplayerAuthority();

    private Node3D _head = null!;
    private double _sendTimer;
    private Vector3 _netPosition;
    private float _netYaw, _netPitch;

    public override void _Ready()
    {
        AddChild(new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.35f, Height = 1.8f },
            Position = new Vector3(0, 0.9f, 0),
        });

        _head = new Node3D { Name = "Head", Position = new Vector3(0, EyeHeight, 0) };
        AddChild(_head);
        Camera = new Camera3D { Name = "Camera", Fov = 80, Near = 0.05f, Far = 4000 };
        _head.AddChild(Camera);
        _netPosition = GlobalPosition;

        if (IsLocal)
        {
            Camera.MakeCurrent();
            Input.MouseMode = Input.MouseModeEnum.Captured;
            Camera.AddChild(new BuildTool { Name = "BuildTool" });
        }
        else
        {
            // Placeholder astronaut. Swap for a Meshy model later (see docs/ART_PIPELINE.md).
            AddChild(new MeshInstance3D
            {
                Mesh = new CapsuleMesh { Radius = 0.35f, Height = 1.8f },
                Position = new Vector3(0, 0.9f, 0),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = PlayerColor(GetMultiplayerAuthority()) },
            });
            _head.AddChild(new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.5f, 0.2f, 0.15f) },
                Position = new Vector3(0, 0, -0.3f),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.1f, 0.6f, 0.9f), EmissionEnabled = true, Emission = new Color(0.1f, 0.5f, 0.8f) },
            });
        }
    }

    public static Color PlayerColor(int peerId) => (peerId % 4) switch
    {
        0 => new Color(0.95f, 0.55f, 0.2f),
        1 => new Color(0.3f, 0.8f, 0.4f),
        2 => new Color(0.8f, 0.35f, 0.75f),
        _ => new Color(0.95f, 0.85f, 0.3f),
    };

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsLocal) return;

        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-motion.Relative.X * MouseSensitivity);
            _head.RotateX(-motion.Relative.Y * MouseSensitivity);
            _head.Rotation = _head.Rotation with { X = Mathf.Clamp(_head.Rotation.X, -1.5f, 1.5f) };
        }
        else if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                ? Input.MouseModeEnum.Visible
                : Input.MouseModeEnum.Captured;
        }
        else if (@event is InputEventMouseButton { Pressed: true } && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsLocal)
        {
            float t = 1f - Mathf.Exp(-15f * (float)delta);
            GlobalPosition = GlobalPosition.Lerp(_netPosition, t);
            Rotation = Rotation with { Y = Mathf.LerpAngle(Rotation.Y, _netYaw, t) };
            _head.Rotation = _head.Rotation with { X = Mathf.LerpAngle(_head.Rotation.X, _netPitch, t) };
            return;
        }

        var v = Velocity;
        if (!IsOnFloor()) v.Y -= Gravity * (float)delta;
        if (Input.IsActionJustPressed("jump") && IsOnFloor()) v.Y = JumpVelocity;

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var dir = (Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();
        float control = IsOnFloor() ? 1f : 0.3f;
        v.X = Mathf.Lerp(v.X, dir.X * WalkSpeed, control);
        v.Z = Mathf.Lerp(v.Z, dir.Z * WalkSpeed, control);
        Velocity = v;
        MoveAndSlide();

        // Fell off the edge of the asteroid: drift back to the landing site.
        if (GlobalPosition.Y < -30) { GlobalPosition = new Vector3(0, 2, 0); Velocity = Vector3.Zero; }

        _sendTimer += delta;
        if (_sendTimer >= SendInterval && Multiplayer.GetPeers().Length > 0)
        {
            _sendTimer = 0;
            Rpc(MethodName.NetPose, GlobalPosition, Rotation.Y, _head.Rotation.X);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered)]
    private void NetPose(Vector3 position, float yaw, float pitch)
    {
        _netPosition = position;
        _netYaw = yaw;
        _netPitch = pitch;
    }
}
