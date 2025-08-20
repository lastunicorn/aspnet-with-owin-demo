# ASP.NET with OWIN

## Step 1 - Install NuGet Package

```cmd
Install-Package Microsoft.Owin.Host.SystemWeb
```

## Step 2 - Add OWIN Startup Class

```c#
public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        ...
    }
}
```

## Step 3 - Add  `OwinStartup` assembly attribute

```c#
[assembly: OwinStartup(typeof(AspNetWithOwinDemo.Startup))]
```

