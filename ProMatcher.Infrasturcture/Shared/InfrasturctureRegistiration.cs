using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Infrasturcture.persistence;
using ProMatcher.Infrasturcture.persistence.Repositories;

namespace ProMatcher.Infrasturcture.Shared
{
    public static class InfrasturctureRegistiration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection service,IConfiguration _Config)
        {
            service.AddDbContext<AppDbContext>(op => op.UseSqlServer(_Config.GetConnectionString("MyConn")));

            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<ICustomerProfileRepository, CustomerProfileRepository>();
            service.AddScoped<IProviderProfileRepository, ProviderProfileRepository>();
            service.AddScoped<ICityRepository, CityRepository>();
            service.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
            service.AddScoped<IServiceRepository, ServiceRepository>();
            service.AddScoped<IProviderServiceRepository, ProviderServiceRepository>();
            service.AddScoped<IProviderServiceListingRepository, ProviderServiceListingRepository>();
            service.AddScoped<IProviderStatisticsRepository, ProviderStatisticsRepository>();
            service.AddScoped<IProviderLocationRepository, ProviderLocationRepository>();
            service.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
            service.AddScoped<IProviderOfferRepository, ProviderOfferRepository>();
            service.AddScoped<IBookingRepository, BookingRepository>();
            service.AddScoped<IAvailabilitySlotRepository, AvailabilitySlotRepository>();
            service.AddScoped<IReviewRepository, ReviewRepository>();
            service.AddScoped<IConversationRepository, ConversationRepository>();
            service.AddScoped<IMessageRepository, MessageRepository>();
            service.AddScoped<INotificationRepository, NotificationRepository>();

            return service;
        }
    }
}
