# AGENTS.md (aws-ms-deploy-assistant)

Read the workspace root `AGENTS.md` first, including its C#/.NET section. This file covers what is specific to this repo. The repo is public.

## What this is

My fork of the AWS Labs AWS Deployment Assistant (originally Apache-2.0, 2016), kept to preserve and maintain that work. It is a command-line tool run from a Visual Studio post-build event, an MSBuild target or a TFS build: it packages build output into a zip, can run plugins over it (the CodeDeploy plugin generates an `appspec.yml` and default lifecycle scripts), and uploads the package to an S3 drop location for CodePipeline. It also manages stored AWS credential profiles. See `Readme.md` for usage.

## Layout

| Folder | What it is | Target |
|---|---|---|
| `AWSDeploymentAssistant` | The CLI (`build` and `profile` verbs, CommandLineParser, log4net, AWS SDK v4 S3) | `netstandard2.0;net10.0`, `OutputType` Exe |
| `CodeDeployPlugin` | Plugin that writes the CodeDeploy AppSpec and embeds the default `.ps1` lifecycle scripts | `netstandard2.0;net10.0` |
| `AWSDeploymentAssistant.Tests`, `CodeDeployPlugin.Tests` | NUnit tests | `net10.0` |
| `DemoSite` | ASP.NET MVC 5 site on .NET Framework 4.8, used as a demo deployment target | SDK-style via `MSBuild.SDK.SystemWeb`, `PackageReference`. Still imports Visual Studio's WebApplication targets, so it builds only on Windows with Visual Studio or Build Tools (`msbuild DemoSite/DemoSite.csproj -restore`); CI's `demosite` job does that on windows-latest |
| `Solution Items` | License header template, `Initialize-Environment.ps1`, README images | Not built |

- `Directory.Build.props` sets the version for every project. `AssemblyVersion` is the wildcard `1.0.0.*` (projects set `Deterministic` false for it) and `FileVersion` is pinned to `1.0.0.0`, since a wildcard file version is invalid (CS7035).
- `CodeDeployPlugin` builds straight into `AWSDeploymentAssistant/bin/<Configuration>/<tfm>/plugins/` (`AppendTargetFrameworkToOutputPath` false, per-TFM `IntermediateOutputPath`) so the CLI finds it. The CLI loads every `*.dll` under `plugins` recursively, so the plugin's reference to the CLI is `Private="false"`: nothing but `CodeDeployPlugin.*` may land there. A stale `plugins/<tfm>/` folder from builds before 2026-12-20 holds a CLI copy; delete it from local `bin/` if you see it.
- `LogFolderPath` and `TempFolderPath` ship empty (`App.config`, `Properties/Settings.settings`). `AppPaths` resolves empty to the per-OS defaults (logs: local application data + `AWS Deployment Assistant/logs`; temp: system temp + `AWS Deployment Assistant`) and expands environment variables in a configured path. Read the folders through `AppPaths`, never `Settings.Default` directly.
- Source files keep the original Amazon Apache-2.0 headers; keep them. Third-party license texts (`License.*.txt`, `Notice.txt`) are copied to the CLI output.

## Building and testing

Needs the .NET 10 SDK on any OS. On the share, build with `-m:1`: parallel builds hit SMB file locks.

```
dotnet test AWSDeploymentAssistant.Tests/AWSDeploymentAssistant.Tests.csproj -c Release
dotnet test CodeDeployPlugin.Tests/CodeDeployPlugin.Tests.csproj -c Release
```

Verified on macOS (2026-12-20): 12/12 and 7/7 tests pass, 0 warnings. `dotnet AWSDeploymentAssistant.dll --help` from `AWSDeploymentAssistant/bin/Release/net10.0` lists the `profile` and `build` verbs. Building `AWSDeploymentAssistant.sln` fails on macOS only because of `DemoSite` (missing `Microsoft.WebApplication.targets`); build the test projects instead, as CI does.

CI (`.github/workflows/ci.yml`, ubuntu-latest, .NET 10.0.x) runs those two `dotnet test` commands on pushes and pull requests to `master`.

## Landing and releases

- Default branch `master`. Work on a branch, open a PR, merge after CI is green.
- The upstream AWS Labs repository is archived. The README tells users to build from source and links the original 2016 release only as history. If this fork ever publishes its own release assets, sign them with a GitHub artifact attestation as the root `AGENTS.md` describes, and tag only when I say so.
