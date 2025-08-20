# Global.asax Events

https://learn.microsoft.com/en-us/previous-versions/aspnet/ms178473(v=vs.100)?redirectedfrom=MSDN

## I) Application Events

### `Application_Error`

Fired when an unhandled exception is encountered within the application.

`Application_Error` can be raised at any phase in the application life cycle.

### `Application_Start`

Called when the first resource (such as a page) in an ASP.NET  application is requested. The `Application_Start` method is called only  one time during the life cycle of an application. You can use this  method to perform startup tasks such as loading data into the cache and  initializing static values.

### `Application_End`

Fired when the last instance of an `HttpApplication` class is destroyed. It's fired only once during an application's lifetime.

## II) Session Events

### `Session_Start`

Fired when a new user visits the application Web site.

### `Session_End`

Fired when a user's session times out, ends, or they leave the application Web site.

## III) Request Events

The following events are raised in order:

### `Application_BeginRequest`

Fired when an application  request is received. It's the first event fired for a request, which is often a page request (URL) that a user enters.

### `Application_AuthenticateRequest`

Fired when the  security module has established the current user's identity as valid. At this point, the user's credentials have been validated.

### `Application_PostAuthenticateRequest`

### `Application_AuthorizeRequest`

Fired when the security module has verified that a user is allowed to access the resources.

### `Application_PostAuthorizeRequest`

### `Application_ResolveRequestCache`

Occurs when ASP.NET finishes an authorization event to let the caching modules serve requests from the cache, bypassing execution of the event  handler.

### `Application_PostResolveRequestCache`

### `Application_PostMapRequestHandler`

Occurs when ASP.NET has mapped the current request to the appropriate event handler.

### `Application_AcquireRequestState`

Fired when the ASP.NET page framework gets the current state (Session state) related to the current request.

### `Application_PostAcquireRequestState`

### `Application_PreRequestHandlerExecute`

Fired before the ASP.NET page framework begins executing an event handler like a page or Web service.

### `ProcessRequest()`

Calls `IHttpHandler.ProcessRequest(HttpContext)` or the asynchronous version `IHttpAsyncHandler.BeginProcessRequest()`

### `Application_PostRequestHandlerExecute`

Fired when the ASP.NET page framework is finished executing an event handler.

### `Application_ReleaseRequestState`

Fired when the  ASP.NET page framework completes execution of all event handlers. This results in all state modules to save their current state data.

### `Application_PostReleaseRequestState`

### `Application_UpdateRequestCache`

Fired when the  ASP.NET page framework completes handler execution to allow caching modules to store responses to be used to handle subsequent requests.

### `Application_PostUpdateRequestCache`

### `Application_EndRequest`

The last event fired for an application request.

`Application_EndRequest` is the only event that is guaranteed to be raised in every request, because a request can be short-circuited. For  example, if two modules handle the `Application_BeginRequest` event and  the first one throws an exception, the `Application_BeginRequest` event  will not be called for the second module. However, the  `Application_EndRequest` method is always called to allow the application  to clean up resources.

### `Applcation_PreSendRequestHeaders`

Occurs just before ASP.NET sends HTTP headers to the client.

### `Application_PreSendRequestContent`

Occurs just before ASP.NET sends content to the client.