using System.Xml.Linq;
using Xunit;

namespace Project.Architecture.Tests;

public sealed class ArchitectureReferenceTests
{
    [Fact]
    public void ApiDoesNotReferenceInfrastructureDirectly()
    {
        string[] references = LoadProjectReferences("src/backend/Project.Api/Project.Api.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Infrastructure", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void WorkerDoesNotReferenceApi()
    {
        string[] references = LoadProjectReferences("src/backend/Project.Worker/Project.Worker.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Api", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ApplicationDoesNotReferenceInfrastructure()
    {
        string[] references = LoadProjectReferences("src/backend/Project.Application/Project.Application.csproj");

        Assert.DoesNotContain(references, reference =>
            reference.Contains("Project.Infrastructure", StringComparison.OrdinalIgnoreCase));
    }

    private static string[] LoadProjectReferences(string relativePath)
    {
        string path = GetRepositoryPath(relativePath);
        var project = XDocument.Load(path);

        return [.. project.Descendants()
            .Where(e => string.Equals(e.Name.LocalName, "ProjectReference", StringComparison.OrdinalIgnoreCase))
            .Select(e => e.Attribute("Include")?.Value ?? string.Empty)];
    }

    private static string GetRepositoryPath(string relativePath)
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));

        return Path.Combine(root, relativePath);
    }
}
