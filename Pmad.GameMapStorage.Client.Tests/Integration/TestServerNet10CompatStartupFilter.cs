using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace Pmad.GameMapStorage.Client.Tests.Integration;

/// <summary>
/// Compatibility workaround for running <c>Microsoft.AspNetCore.Mvc.Testing</c> 8.x
/// <c>TestServer</c> rolled forward onto the .NET 9+ runtime (<c>DOTNET_ROLL_FORWARD=LatestMajor</c>).
/// Replaces TestServer's response body <c>PipeWriter</c> with a <see cref="StreamResponseBodyFeature"/>
/// backed by the runtime's <c>StreamPipeWriter</c>, which implements <c>UnflushedBytes</c>.
/// No-op on .NET 8 runtimes.
/// </summary>
internal sealed class TestServerNet10CompatStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        if (Environment.Version.Major < 9)
        {
            return next;
        }

        return app =>
        {
            app.Use(async (context, nextMiddleware) =>
            {
                var original = context.Features.Get<IHttpResponseBodyFeature>();
                if (original is null)
                {
                    await nextMiddleware();
                    return;
                }

                var wrapped = new StreamResponseBodyFeature(original.Stream);
                context.Features.Set<IHttpResponseBodyFeature>(wrapped);
                try
                {
                    await nextMiddleware();
                    await wrapped.CompleteAsync();
                }
                finally
                {
                    context.Features.Set(original);
                }
            });

            next(app);
        };
    }
}
