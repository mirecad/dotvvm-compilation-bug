using AwesomeAssertions;
using DotVVM.Framework.Compilation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit.v3;

namespace Dotvvm.Compilation.Bug.Tests;

public class DotvvmCompilationTests(ITestOutputHelper output)
{
    [Fact]
    public async Task CompileAllViews_Succeeds()
    {
        var webApplicationFactory = new WebApplicationFactory<Program>();
        var dotvvmViewCompilationService = webApplicationFactory.Services.GetRequiredService<IDotvvmViewCompilationService>();

        var wasCompilationSuccessful = await dotvvmViewCompilationService.CompileAll(forceRecompile: true);

        if (wasCompilationSuccessful == false)
        {
            var errors = dotvvmViewCompilationService.GetFilesWithFailedCompilation();
            foreach (var dotHtmlFileInfo in errors)
            {
                output.WriteLine($"Failed to compile {dotHtmlFileInfo.VirtualPath}:");
                output.WriteLine(dotHtmlFileInfo.Exception?.ToString() ?? "(no exception)");
            }
        }

        wasCompilationSuccessful.Should().BeTrue();
    }
}