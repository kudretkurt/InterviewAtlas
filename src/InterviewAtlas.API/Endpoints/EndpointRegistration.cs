namespace InterviewAtlas.API.Endpoints;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapClientEndpoints();
        app.MapClientUnitEndpoints();
        app.MapInterviewLogEndpoints();
        app.MapIdentityAdminEndpoints();
        return app;
    }
}
