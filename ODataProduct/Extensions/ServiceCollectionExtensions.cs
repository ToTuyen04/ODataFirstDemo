using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using ODataProduct.Db.Models;

namespace ODataProduct.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddODataConfiguration(this IServiceCollection services)
        {
            services.AddControllers().AddOData(option => option
                .Select().Filter().Count().OrderBy()
                .Expand().SetMaxTop(100)
                .AddRouteComponents("odata", GetEdmModel()));
            return services;
        }
        private static IEdmModel GetEdmModel()
        {
            ODataConventionModelBuilder modelBuilder = new ODataConventionModelBuilder();
            modelBuilder.EntitySet<Gadgets>("GadgetsOdata");
            return modelBuilder.GetEdmModel();
        }
    }
}
