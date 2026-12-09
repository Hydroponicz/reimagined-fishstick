using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory.World;

/// <summary>
/// The asteroid surface, ore patches, and the space backdrop. Everything is generated
/// from the asteroid seed, so all players see the same rock without sending any meshes.
/// This is deliberately simple: a flat build plateau on a big lumpy rock. See the design
/// doc for why the buildable surface is flat rather than a full sphere.
/// </summary>
public partial class AsteroidView : Node3D
{
    public void Build(Asteroid asteroid)
    {
        float size = asteroid.Radius * 2 + 1;
        var rng = new DeterministicRng((uint)asteroid.Seed ^ 0xA5A5A5u);

        // Build plateau with collision.
        var groundMat = new StandardMaterial3D
        {
            AlbedoTexture = new NoiseTexture2D
            {
                Width = 512, Height = 512, Seamless = true,
                Noise = new FastNoiseLite { Frequency = 0.02f, Seed = asteroid.Seed },
                ColorRamp = new Gradient { Colors = new[] { new Color(0.22f, 0.2f, 0.22f), new Color(0.42f, 0.38f, 0.36f) } },
            },
            Uv1Scale = new Vector3(8, 8, 8),
            Roughness = 1f,
        };
        AddChild(new MeshInstance3D { Name = "Ground", Mesh = new PlaneMesh { Size = new Vector2(size, size) }, MaterialOverride = groundMat });
        var body = new StaticBody3D { Name = "GroundBody" };
        body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(size, 2, size) }, Position = new Vector3(0, -1, 0) });
        AddChild(body);

        // The bulk of the asteroid below the plateau, for silhouette.
        var rockMat = new StandardMaterial3D { AlbedoColor = new Color(0.25f, 0.23f, 0.24f), Roughness = 1f };
        AddChild(new MeshInstance3D
        {
            Name = "AsteroidBody",
            Mesh = new SphereMesh { Radius = size * 0.75f, Height = size * 1.1f, RadialSegments = 14, Rings = 8 },
            Position = new Vector3(0, -size * 0.56f, 0),
            MaterialOverride = rockMat,
        });

        // Ore patches.
        foreach (var (x, z, r, ore) in asteroid.Deposits)
        {
            AddChild(new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = r + 0.5f, BottomRadius = r + 0.5f, Height = 0.04f, RadialSegments = 24 },
                Position = new Vector3(x + 0.5f, 0.01f, z + 0.5f),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = BuildingVisuals.ItemColor(ore) * 1.2f, Roughness = 0.9f },
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            });
        }

        // Boulders around the edge (decoration only, no collision yet).
        for (int i = 0; i < 40; i++)
        {
            float angle = rng.Range(0, 6283) / 1000f;
            float dist = asteroid.Radius * (0.85f + rng.Range(0, 30) / 100f);
            float s = 0.8f + rng.Range(0, 300) / 100f;
            AddChild(new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = s, Height = s * 1.4f, RadialSegments = 6, Rings = 4 },
                Position = new Vector3(Mathf.Cos(angle) * dist, s * 0.2f, Mathf.Sin(angle) * dist),
                Rotation = new Vector3(rng.Range(0, 300) / 100f, rng.Range(0, 628) / 100f, 0),
                MaterialOverride = rockMat,
            });
        }

        BuildSpace(ref rng);
    }

    private void BuildSpace(ref DeterministicRng rng)
    {
        AddChild(new WorldEnvironment
        {
            Environment = new Environment
            {
                BackgroundMode = Environment.BGMode.Sky,
                Sky = new Sky
                {
                    SkyMaterial = new ProceduralSkyMaterial
                    {
                        SkyTopColor = new Color(0.01f, 0.01f, 0.03f),
                        SkyHorizonColor = new Color(0.05f, 0.04f, 0.1f),
                        GroundBottomColor = new Color(0.01f, 0.01f, 0.02f),
                        GroundHorizonColor = new Color(0.05f, 0.04f, 0.1f),
                        SunAngleMax = 5f,
                    },
                },
                AmbientLightSource = Environment.AmbientSource.Color,
                AmbientLightColor = new Color(0.35f, 0.38f, 0.5f),
                AmbientLightEnergy = 0.6f,
                TonemapMode = Environment.ToneMapper.Aces,
                GlowEnabled = true,
            },
        });

        AddChild(new DirectionalLight3D
        {
            Name = "Sun",
            Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(30), 0),
            LightEnergy = 1.4f,
            ShadowEnabled = true,
        });

        // Stars: one MultiMesh of tiny unshaded quads on a far sphere.
        var stars = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            Mesh = new QuadMesh
            {
                Size = new Vector2(2.5f, 2.5f),
                Material = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                    AlbedoColor = new Color(1, 1, 1),
                },
            },
            InstanceCount = 1500,
        };
        for (int i = 0; i < stars.InstanceCount; i++)
        {
            var d = new Vector3(rng.Range(-1000, 1000), rng.Range(-1000, 1000), rng.Range(-1000, 1000)).Normalized();
            stars.SetInstanceTransform(i, new Transform3D(Basis.Identity, d * 1800f));
        }
        AddChild(new MultiMeshInstance3D { Name = "Stars", Multimesh = stars, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });

        // A big gas giant and some distant asteroids: places to fly to later.
        AddChild(new MeshInstance3D
        {
            Name = "Planet",
            Mesh = new SphereMesh { Radius = 400, Height = 800 },
            Position = new Vector3(-900, 250, -1400),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.55f, 0.4f, 0.7f), Roughness = 1f },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        for (int i = 0; i < 12; i++)
        {
            float s = rng.Range(10, 60);
            AddChild(new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = s, Height = s * 1.3f, RadialSegments = 8, Rings = 5 },
                Position = new Vector3(rng.Range(-900, 900), rng.Range(-150, 250), rng.Range(-900, 900)).Normalized() * rng.Range(300, 800),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.3f, 0.28f, 0.3f), Roughness = 1f },
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            });
        }
    }
}
