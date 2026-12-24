using Helm.NET;
using Helm.NET.Scenarios;
using Xunit;

namespace Helm.NET.Tests.E2E.AOT;

public sealed class HelmClientAotE2ETests
{
    [Fact]
    public void PublicApiScenariosPass()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("HELM_TEST_CLUSTER"), "true", StringComparison.OrdinalIgnoreCase))
            throw Xunit.Sdk.SkipException.ForSkip("Set HELM_TEST_CLUSTER=true to run the Kind-backed NativeAOT scenarios.");

        var helm = new HelmClient(new HelmClientOptions { DefaultNamespace = "helm-net-aot" });

        HelmClientScenarios.RunAll(helm, options => new HelmClient(options), clusterLifecycle: true);
    }
}
