namespace CodeDeployPlugin.Tests;

public class AppSpecModelTests
{
    [Test]
    public void HookEvent_DefaultTimeout_IsConfiguredValue()
    {
        var hook = new HookEvent();

        global::NUnit.Framework.Assert.That(hook.Timeout, Is.EqualTo(3600));
    }

    [Test]
    public void FileSection_Add_AddsExpectedTask()
    {
        var files = new FileSection();

        files.Add("\\", "c:\\deploy");

        var task = files.Single();
        global::NUnit.Framework.Assert.That(task.Source, Is.EqualTo("\\"));
        global::NUnit.Framework.Assert.That(task.Destination, Is.EqualTo("c:\\deploy"));
    }

    [Test]
    public void HookEventCollection_Add_AddsLocationWithDefaultTimeout()
    {
        var hooks = new HookEventCollection();

        hooks.Add("scripts/start.ps1");

        var hook = hooks.Single();
        global::NUnit.Framework.Assert.That(hook.Location, Is.EqualTo("scripts/start.ps1"));
        global::NUnit.Framework.Assert.That(hook.Timeout, Is.EqualTo(3600));
    }

    [Test]
    public void Serialize_PopulatedAppSpec_ProducesPinnedYaml()
    {
        // Pins the appspec.yml text the generator writes, so a YamlDotNet upgrade
        // that changes the output fails here instead of in a CodeDeploy deployment.
        var spec = new AppSpec { OS = "windows" };
        spec.Files.Add("\\", "c:\\inetpub\\wwwroot\\Demo Site");
        spec.Hooks.ApplicationStop.Add("scripts/stop.ps1");
        spec.Hooks.BeforeInstall.Add("scripts/before-install.ps1");
        spec.Hooks.ApplicationStart.Add("scripts/start.ps1");

        var writer = new StringWriter();
        new YamlDotNet.Serialization.Serializer().Serialize(writer, spec);

        var expected = string.Join("\n",
            "version: 0.0",
            "os: windows",
            "files:",
            "- source: \"\\\\\"",
            "  destination: \"c:\\\\inetpub\\\\wwwroot\\\\Demo Site\"",
            "hooks:",
            "  ApplicationStop:",
            "  - location: \"scripts/stop.ps1\"",
            "    timeout: 3600",
            "  BeforeInstall:",
            "  - location: \"scripts/before-install.ps1\"",
            "    timeout: 3600",
            "  AfterInstall: ",
            "  ApplicationStart:",
            "  - location: \"scripts/start.ps1\"",
            "    timeout: 3600",
            "  ValidateService: ",
            "");
        global::NUnit.Framework.Assert.That(writer.ToString().Replace("\r\n", "\n"), Is.EqualTo(expected));
    }
}
