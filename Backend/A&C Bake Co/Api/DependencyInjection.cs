namespace Api
{
    public static class DependencyInjection 
    {
        public static IServiceCollection AddApi(this IServiceCollection service)
        {
            service.AddControllers();
            service.AddOpenApi();
            service.AddProblemDetails();
            service.AddExceptionHandler<GlobalExceptionHandler>();

            return service;
        }
    }
}
