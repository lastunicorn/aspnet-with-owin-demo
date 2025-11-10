# Home Page

When the Home page is requested, the two middleware are executed before the `AuthenticateRequest` event.

```
iisexpress.exe Information: 0 : AspNetWithOwinDemo.WebApiApplication.Application_BeginRequest
Current IIS event: AuthenticateRequest Msg: 1st Middleware
Current IIS event: AuthenticateRequest Msg: 2nd Middleware
iisexpress.exe Information: 0 : AspNetWithOwinDemo.WebApiApplication.Application_AuthenticateRequest
iisexpress.exe Information: 0 : AspNetWithOwinDemo.WebApiApplication.Application_EndRequest
```

