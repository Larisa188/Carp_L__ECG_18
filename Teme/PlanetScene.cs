using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class PlanetScene : Scene
{
    private const string NewPlanetAction = "planetă: sămânță nouă";
    private const string ToggleCloudsAction = "planetă: nori pornit/oprit";

    private Material _planet = null!;
    private Tween _seedTween = null!;
    private Tween _cloudTween = null!;
    private readonly Random _random = new(42);

    private bool _cloudsVisible = true;
    private int _planetCount = 1;

    public override string Name => "planetă (Varianta C)";

    public override IEnumerable<string> ActionNames => new[] { NewPlanetAction, ToggleCloudsAction };

    public override string Status =>
        $"planetă #{_planetCount} | nori: {(_cloudsVisible ? "da" : "nu")}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 0.8f, 4.2f);
        CameraTarget = new Vector3(0.0f, 0.5f, 0.0f);

        input.Bind(NewPlanetAction, Keys.R);
        input.Bind(ToggleCloudsAction, Keys.Space);

        Mesh grid = AddMesh(Shapes.Grid(10, 1.0f, new Color4(0.30f, 0.33f, 0.38f, 1.0f)));
        Mesh sphere = AddMesh(Shapes.ShadedSphere(1.35f, 64, 32));

        AddObject("podea", grid);

        _planet = AddMaterial("planetă", "procedural.vert", "planet.frag")
            .Param("uSeaLevel", 0.25f, 0.75f, 0.48f)
            .Param("uNoiseScale", 0.8f, 5.0f, 2.2f)
            .Param("uCloudSpeed", 0.0f, 0.5f, 0.06f)
            .Param("uPolarCap", 0.45f, 0.95f, 0.74f)
            .Param("uOctaves", 1, 7, 5);

        Vector3 initialSeed = new(1.2f, 3.4f, 5.6f);
        Vector3 initialCloud = new(1.0f, 0.0f, 0.0f);

        _seedTween = new Tween(initialSeed, initialSeed, 1.2f, Easing.EaseInOut);
        _cloudTween = new Tween(initialCloud, initialCloud, 0.7f, Easing.EaseInOut);

        _planet.Uniforms.Set("uSeed", initialSeed);
        _planet.Uniforms.Set("uCloudOpacity", initialCloud.X);

        SceneObject planetObj = AddObject("planetă", sphere, _planet);
        planetObj.Transform.Position = new Vector3(0.0f, 0.65f, 0.0f);
        planetObj.Spin = new Vector3(0.0f, 12.0f, 0.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        if (input.WasPressed(NewPlanetAction))
        {
            Vector3 nextSeed = new(
                _random.NextSingle() * 40.0f,
                _random.NextSingle() * 40.0f,
                _random.NextSingle() * 40.0f
            );
            _seedTween.GoTo(nextSeed, 1.2f);
            _planetCount++;
            ConsolePanel.PrintMessage($"planetă nouă #{_planetCount}");
        }

        if (input.WasPressed(ToggleCloudsAction))
        {
            _cloudsVisible = !_cloudsVisible;
            float targetCloud = _cloudsVisible ? 1.0f : 0.0f;
            _cloudTween.GoTo(new Vector3(targetCloud, 0.0f, 0.0f), 0.7f);
            ConsolePanel.PrintMessage($"nori: {(_cloudsVisible ? "activați" : "ascunși")}");
        }

        _seedTween.Update(dt);
        _cloudTween.Update(dt);

        _planet.Uniforms.Set("uSeed", _seedTween.Value);
        _planet.Uniforms.Set("uCloudOpacity", _cloudTween.Value.X);
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe()) yield return line;
        yield return $"Planetă curentă: #{_planetCount}";
        yield return $"Nori vizibili  : {(_cloudsVisible ? "da" : "nu")}";
        yield return $"Sămânță zgomot : ({_seedTween.Value.X:F2}, {_seedTween.Value.Y:F2}, {_seedTween.Value.Z:F2})";
    }
}