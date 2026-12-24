# Helm.NET

[![NuGet](https://img.shields.io/nuget/vpre/Helm.NET.svg?style=flat-square)](https://www.nuget.org/packages/Helm.NET)
[![Downloads](https://img.shields.io/nuget/dt/Helm.NET.svg?style=flat-square)](https://www.nuget.org/packages/Helm.NET)
[![codecov](https://codecov.io/gh/IvanJosipovic/Helm.NET/graph/badge.svg?token=nZGzjHvaDh)](https://codecov.io/gh/IvanJosipovic/Helm.NET)

Helm.NET is a typed .NET client for Helm. It calls Helm's Go action library through a native shim; it does not start the Helm CLI executable.

## Install

```sh
dotnet add package Helm.NET
```

Native libraries are included for Windows, Linux, and macOS on x64 and ARM64.

## Quick start

```csharp
using Helm.NET;
using System.Text.Json;

var helm = new HelmClient(new HelmClientOptions
{
    DefaultNamespace = "apps"
});

helm.RepoAdd("bitnami", "https://charts.bitnami.com/bitnami");
helm.RepoUpdate();

var charts = helm.SearchRepo("nginx", versions: true);
var preview = helm.Template("preview", "bitnami/nginx");
using var valuesJson = JsonDocument.Parse("""{"replicaCount":2}""");
var release = helm.Install("my-release", "bitnami/nginx",
    namespaceName: "apps",
    setValues: valuesJson.RootElement,
    wait: true);

var status = helm.Status("my-release");
var manifest = helm.GetManifest("my-release");
var values = helm.GetValues("my-release");
var replicas = values.GetProperty("replicaCount").GetInt32();
```

## API

| Area | Methods |
| --- | --- |
| Releases | `List`, `Status`, `History`, `GetValues`, `GetManifest` |
| Chart actions | `Template`, `Install`, `Upgrade`, `Rollback`, `Uninstall` |
| Repositories | `RepoAdd`, `RepoList`, `RepoRemove`, `RepoUpdate`, `SearchRepo` |

The action API supports `ListReleases`, `Template`, `Install`, `Upgrade`, `Uninstall`, `Status`, `History`, `Rollback`, `GetValues`, and chart repository operations. Chart values are passed and returned as `JsonElement`, preserving their full JSON shape without dictionary wrappers. Configure kubeconfig, context, namespace, repository paths, registry config, and the release storage driver with `HelmClientOptions`.

`setValues` accepts a `JsonElement` containing a JSON object. `GetValues` returns that object as a `JsonElement`; pass `revision` to read an older release revision or `all: true` to include chart defaults.

`namespaceName` can be supplied per call; pass `null`, or use a convenience overload that omits it, to apply `HelmClientOptions.DefaultNamespace`. `List(allNamespaces: true)` lists releases across namespaces.

Chart actions accept values files and inline values, chart version selection, wait and timeout controls, dry-run, hook and post-renderer controls, and chart repository download settings. `SearchRepo` searches configured repository indexes; run `RepoUpdate` to refresh them. Repository and OCI chart references follow Helm resolution rules. OCI credentials use `RegistryConfig`.

## Client options

`HelmClientOptions` configures client-wide defaults:

| Option | Purpose |
| --- | --- |
| `Kubeconfig`, `KubeContext` | Kubernetes connection |
| `DefaultNamespace` | Namespace used when a call omits `namespaceName` |
| `RepositoryConfig`, `RepositoryCache` | Helm chart repository files |
| `RegistryConfig` | OCI registry credentials |
| `HelmDriver` | Helm release storage driver |

## Development

The Go shim and pinned Helm dependency are in `native/helm-shim`. CI builds and tests the native libraries for all six supported runtimes and packages those same artifacts for release.

To run native-backed tests locally, install the Go version specified in `go.mod` and a C compiler, then build the shim for your host runtime. For example, on Windows x64:

```powershell
cd native\helm-shim
$env:CGO_ENABLED = "1"
New-Item -ItemType Directory -Force ..\..\src\Helm.NET\runtimes\win-x64\native | Out-Null
go build -buildmode=c-shared -o ..\..\src\Helm.NET\runtimes\win-x64\native\helmshim.dll .
```

For Linux or macOS, use the matching runtime directory and `libhelmshim.so` or `libhelmshim.dylib`. Packaging requires libraries for all six runtimes. Managed tests are in `tests/Helm.NET.Tests`; set `HELM_TEST_CLUSTER=true` with a configured Kind cluster to run the shared managed and NativeAOT end-to-end scenarios.
