using CleanShop.Application;
using CleanShop.Domain;

namespace CleanShop.Tests;

public class ArchitectureTests
{
    [Theory]
    [InlineData(typeof(Order))]
    [InlineData(typeof(IOrderRepository))]
    public void Inner_layers_do_not_use_outer_layers(Type typeInLayer)
    {
        var references = typeInLayer.Assembly.GetReferencedAssemblies().Select(a => a.Name!);

        Assert.DoesNotContain(references, name =>
            name.StartsWith("Microsoft.EntityFrameworkCore") ||
            name.StartsWith("Microsoft.AspNetCore") ||
            name is "CleanShop.Infrastructure" or "CleanShop.Api");
    }
}
