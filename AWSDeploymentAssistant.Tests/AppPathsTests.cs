using AWSDeploymentAssistant;

namespace AWSDeploymentAssistant.Tests;

public class AppPathsTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Resolve_EmptySetting_ReturnsFallback(string? configured)
    {
        global::NUnit.Framework.Assert.That(AppPaths.Resolve(configured!, "fallback"), Is.EqualTo("fallback"));
    }

    [Test]
    public void Resolve_ConfiguredPath_ReturnsItTrimmed()
    {
        string configured = Path.Combine(Path.GetTempPath(), "custom-logs");

        global::NUnit.Framework.Assert.That(AppPaths.Resolve("  " + configured + "  ", "fallback"), Is.EqualTo(configured));
    }

    [Test]
    public void Resolve_ExpandsEnvironmentVariables()
    {
        const string name = "AWS_DEPLOY_ASSISTANT_TEST_ROOT";
        Environment.SetEnvironmentVariable(name, "expanded-root");

        try {
            global::NUnit.Framework.Assert.That(AppPaths.Resolve("%" + name + "%/logs", "fallback"), Is.EqualTo("expanded-root/logs"));
        } finally {
            Environment.SetEnvironmentVariable(name, null);
        }
    }

    [Test]
    public void Defaults_AreRootedAndPortable()
    {
        global::NUnit.Framework.Assert.Multiple(() => {
            global::NUnit.Framework.Assert.That(Path.IsPathRooted(AppPaths.DefaultLogFolderPath), Is.True);
            global::NUnit.Framework.Assert.That(Path.IsPathRooted(AppPaths.DefaultTempFolderPath), Is.True);
            global::NUnit.Framework.Assert.That(AppPaths.DefaultLogFolderPath, Does.EndWith(Path.Combine("AWS Deployment Assistant", "logs")));
            global::NUnit.Framework.Assert.That(AppPaths.DefaultTempFolderPath, Does.StartWith(Path.GetTempPath()));
            global::NUnit.Framework.Assert.That(AppPaths.DefaultLogFolderPath, Does.Not.Contain(@"C:\temp"));
        });
    }

    [Test]
    public void ShippedSettings_UseTheDefaults()
    {
        // App.config ships empty values, so the resolved paths are the per-OS defaults.
        global::NUnit.Framework.Assert.Multiple(() => {
            global::NUnit.Framework.Assert.That(AppPaths.LogFolderPath, Is.EqualTo(AppPaths.DefaultLogFolderPath));
            global::NUnit.Framework.Assert.That(AppPaths.TempFolderPath, Is.EqualTo(AppPaths.DefaultTempFolderPath));
        });
    }
}
