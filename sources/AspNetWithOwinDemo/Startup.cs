using System.IO;
using System.Web;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;
using Owin;

[assembly: OwinStartup(typeof(AspNetWithOwinDemo.Startup))]

namespace AspNetWithOwinDemo
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.Use((context, next) =>
            {
                PrintCurrentIntegratedPipelineStage(context, "1st Middleware");
                return next.Invoke();
            });

            app.Use((context, next) =>
            {
                PrintCurrentIntegratedPipelineStage(context, "2nd Middleware");
                return next.Invoke();
            });

            app.UseStageMarker(PipelineStage.Authenticate);

            //app.Run(context =>
            //{
            //    PrintCurrentIntegratedPipelineStage(context, "3rd Middleware");
            //    return context.Response.WriteAsync("Hello world");
            //});

            app.UseStageMarker(PipelineStage.ResolveCache);
        }

        private void PrintCurrentIntegratedPipelineStage(IOwinContext context, string msg)
        {
            TextWriter textWriter = context.Get<TextWriter>("host.TraceOutput");

            RequestNotification currentIntegratedPipelineStage = HttpContext.Current.CurrentNotification;
            textWriter.WriteLine($"Current IIS event: {currentIntegratedPipelineStage} Msg: {msg}");
        }
    }
}