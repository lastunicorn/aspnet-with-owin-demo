# ASP.NET with OWIN

## Step 1 - Install NuGet Package

```cmd
Install-Package Owin
Install-Package Microsoft.Owin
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

Add the `OwinStartup` assembly attribute in the `AssemblyInfo.cs` file.

```c#
[assembly: OwinStartup(typeof(AspNetWithOwinDemo.Startup))]
```

