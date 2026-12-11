// Varianta A: o scena de noapte
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc.Teme;

public sealed class NightScene : Scene
{
    private const string ActionToggleLamp = "Tema.ToggleLamp";
    private const string ActionToggleSpot = "Tema.ToggleSpot";

    private readonly Vector3[] _lampPositions =
    {
        new(-4.5f, 2.2f, -3.5f),
        new( 4.5f, 2.2f, -3.5f),
        new(-4.5f, 2.2f,  3.5f),
        new( 4.5f, 2.2f,  3.5f),
    };

    private readonly float[] _lampBasePower = { 1.0f, 1.0f, 1.0f, 1.0f };
    private readonly float[] _lampTargetPower = { 1.0f, 1.0f, 1.0f, 1.0f };
    private readonly bool[] _lampOn = { true, true, true, true };
    private int _nextLampToggle;

    private float _spotPower = 1.0f;
    private float _spotTargetPower = 1.0f;
    private bool _spotOn = true;

    private float _time;
    private readonly float _moonStrength = 0.35f;
    private readonly float _spotAngle = 18.0f;
    private readonly float _ks = 0.5f;
    private readonly float _shininess = 32.0f;

    private Material _nightMat = null!;
    private Material _bulbMat = null!;
    private readonly SceneObject[] _bulbObjs = new SceneObject[4];

    public override string Name => "Tema - Varianta A: Noaptea";
    public override IEnumerable<string> ActionNames => new[] { ActionToggleLamp, ActionToggleSpot };

    protected override void Load(Input input)
    {
        input.Bind(ActionToggleLamp, Keys.E);
        input.Bind(ActionToggleSpot, Keys.Q);

        CameraPosition = new Vector3(0.0f, 4.5f, 10.5f);
        CameraTarget = new Vector3(0.0f, 1.2f, 0.0f);

        _nightMat = AddMaterial("noapte", "night.vert", "night.frag");
        _bulbMat = AddMaterial("becuri", "basic.vert", "basic.frag");

        Mesh quad = AddMesh(Shapes.Quad(20.0f, 20.0f));
        Mesh cube = AddMesh(Shapes.Cube());
        Mesh sphere = AddMesh(Shapes.Sphere(0.35f, 20, 14));
        Mesh torus = AddMesh(Shapes.Torus(0.6f, 0.2f, 28, 16));

        
        var ground = AddObject("Sol", quad, _nightMat);
        ground.Transform.Rotation = new Vector3(-90.0f, 0.0f, 0.0f);
        ground.Tint = new Color4(0.22f, 0.24f, 0.28f, 1.0f);

        var building1 = AddObject("Cladire 1", cube, _nightMat);
        building1.Transform.Position = new Vector3(-2.6f, 2.1f, -5.2f);
        building1.Transform.Scale = new Vector3(2.5f, 4.2f, 2.2f);
        building1.Tint = new Color4(0.78f, 0.58f, 0.45f, 1.0f);

        var building2 = AddObject("Cladire 2", cube, _nightMat);
        building2.Transform.Position = new Vector3(2.4f, 1.3f, -5.0f);
        building2.Transform.Scale = new Vector3(3.2f, 2.6f, 2.4f);
        building2.Tint = new Color4(0.72f, 0.74f, 0.80f, 1.0f);

        var pedestal = AddObject("Soclu", cube, _nightMat);
        pedestal.Transform.Position = new Vector3(0.0f, 0.55f, 0.0f);
        pedestal.Transform.Scale = new Vector3(1.2f, 1.1f, 1.2f);
        pedestal.Tint = new Color4(0.85f, 0.85f, 0.88f, 1.0f);

        var torusObj = AddObject("Sculptura", torus, _nightMat);
        torusObj.Transform.Position = new Vector3(0.0f, 1.85f, 0.0f);
        torusObj.Spin = new Vector3(0.0f, 45.0f, 0.0f);
        torusObj.Tint = new Color4(0.95f, 0.78f, 0.25f, 1.0f);

        AddTree("Copac stanga", new Vector3(-5.2f, 0.0f, 0.2f), cube, sphere);
        AddTree("Copac dreapta", new Vector3(5.2f, 0.0f, 0.2f), cube, sphere);

        for (int i = 0; i < 4; i++)
        {
            Vector3 p = _lampPositions[i];

            var pole = AddObject($"Stalp {i + 1}", cube, _nightMat);
            pole.Transform.Position = new Vector3(p.X, p.Y * 0.5f, p.Z);
            pole.Transform.Scale = new Vector3(0.12f, p.Y, 0.12f);
            pole.Tint = new Color4(0.25f, 0.27f, 0.30f, 1.0f);

            var bulb = AddObject($"Bec {i + 1}", sphere, _bulbMat);
            bulb.Transform.Position = p;
            bulb.Transform.Scale = new Vector3(0.45f);
            bulb.ShowNormals = false;
            _bulbObjs[i] = bulb;
        }
    }

    private void AddTree(string prefix, Vector3 pos, Mesh trunkMesh, Mesh crownMesh)
    {
        var trunk = AddObject($"{prefix} trunchi", trunkMesh, _nightMat);
        trunk.Transform.Position = pos + new Vector3(0.0f, 0.75f, 0.0f);
        trunk.Transform.Scale = new Vector3(0.28f, 1.5f, 0.28f);
        trunk.Tint = new Color4(0.42f, 0.28f, 0.18f, 1.0f);

        var crown = AddObject($"{prefix} coroana", crownMesh, _nightMat);
        crown.Transform.Position = pos + new Vector3(0.0f, 2.0f, 0.0f);
        crown.Transform.Scale = new Vector3(1.8f, 2.2f, 1.8f);
        crown.Tint = new Color4(0.20f, 0.52f, 0.26f, 1.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        if (dt <= 0.0f) return;
        _time += dt;

        
        if (input.WasPressed(ActionToggleLamp))
        {
            int idx = _nextLampToggle;
            _nextLampToggle = (_nextLampToggle + 1) % 4;
            _lampOn[idx] = !_lampOn[idx];
            _lampTargetPower[idx] = _lampOn[idx] ? 1.0f : 0.0f;
            ConsolePanel.PrintMessage($"Felinarul {idx + 1}: {(_lampOn[idx] ? "aprins" : "stins")}");
        }

        if (input.WasPressed(ActionToggleSpot))
        {
            _spotOn = !_spotOn;
            _spotTargetPower = _spotOn ? 1.0f : 0.0f;
            ConsolePanel.PrintMessage($"Lanterna: {(_spotOn ? "pornita" : "oprita")}");
        }

        float rate = 1.0f / 0.5f;
        for (int i = 0; i < 4; i++)
        {
            _lampBasePower[i] = StepToward(_lampBasePower[i], _lampTargetPower[i], rate * dt);
            float flicker = 1.0f + 0.06f * MathF.Sin(_time * (5.0f + i * 1.7f) + i);
            float power = _lampBasePower[i] * flicker;
            float glow = 0.15f + 0.85f * power;
            _bulbObjs[i].Tint = new Color4(1.0f * glow, 0.88f * glow, 0.55f * glow, 1.0f);
        }

        _spotPower = StepToward(_spotPower, _spotTargetPower, (1.0f / 0.35f) * dt);
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        frame.Set("uAmbient", new Vector3(0.05f, 0.07f, 0.12f));
        frame.Set("uMoonDir", new Vector3(-0.4f, -1.0f, -0.3f));
        frame.Set("uMoonColor", new Vector3(0.55f, 0.68f, 1.0f));
        frame.Set("uMoonStrength", _moonStrength);

        frame.Set("uLampColor", new Vector3(1.0f, 0.82f, 0.48f));
        for (int i = 0; i < 4; i++)
        {
            float flicker = 1.0f + 0.06f * MathF.Sin(_time * (5.0f + i * 1.7f) + i);
            frame.Set($"uLampPos[{i}]", _lampPositions[i]);
            frame.Set($"uLampPower[{i}]", _lampBasePower[i] * flicker);
        }

        Vector3 spotDir = Vector3.Normalize(Camera.Target - Camera.Position);
        frame.Set("uSpotPos", Camera.Position);
        frame.Set("uSpotDir", spotDir);
        frame.Set("uSpotPower", _spotPower);
        frame.Set("uSpotAngle", _spotAngle);

        frame.Set("uKs", _ks);
        frame.Set("uShininess", _shininess);
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Tema A         : luna={_moonStrength:0.00}, lanterna={(_spotOn ? "ON" : "OFF")} ({_spotAngle:0}°), felinare={_lampOn.Count(x => x)}/4";
    }

    private static float StepToward(float current, float target, float maxDelta)
    {
        if (MathF.Abs(target - current) <= maxDelta) return target;
        return current + MathF.Sign(target - current) * maxDelta;
    }
}