namespace Day_1.MiddleWares
{
    public static class ExceptionMiddleWareEtenstion
    {
        public static void UseExceptionMiddleware(this IApplicationBuilder applicationBuilder)
        {
            applicationBuilder.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
