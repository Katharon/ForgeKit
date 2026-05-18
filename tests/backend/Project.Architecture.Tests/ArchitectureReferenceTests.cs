using System.Xml.Linq;

namespace Project.Architecture.Tests;

public sealed class ArchitectureReferenceTests
{
    [Fact]
    public void Api_ShouldNotReferenceInfrastructureDirectly()
    {
        var references = LoadProjectReferences("../../../../src/backend/Project.Api/Project.Api.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Infrastructure", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Worker_ShouldNotReferenceApi()
    {
        var references = LoadProjectReferences("../../../../src/backend/Project.Worker/Project.Worker.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Api", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Application_ShouldNotReferenceInfrastructure()
    {
        var references = LoadProjectReferences("../../../../src/backend/Project.Application/Project.Application.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Infrastructure", StringComparison.OrdinalIgnoreCase));
    }

    private static string[] LoadProjectReferences(string path)
    {
        var project = XDocument.Load(path);

        return project.Descendants()
            .Where(e => e.Name.LocalName == "ProjectReference")
            .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
            .ToArray();
    }
}
