using Microsoft.EntityFrameworkCore;
using ProMatcher.Core.Entities;
using ProMatcher.Infrasturcture.persistence.Config;

namespace ProMatcher.Infrasturcture.persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
        public DbSet<ProviderProfile> ProviderProfiles => Set<ProviderProfile>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ProviderService> ProviderServices => Set<ProviderService>();
        public DbSet<ProviderServiceListing> ProviderServiceListings => Set<ProviderServiceListing>();
        public DbSet<ProviderStatistics> ProviderStatistics => Set<ProviderStatistics>();
        public DbSet<ProviderLocation> ProviderLocations => Set<ProviderLocation>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<ProviderOffer> ProviderOffers => Set<ProviderOffer>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerProfileConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderProfileConfiguration());
            modelBuilder.ApplyConfiguration(new CityConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderServiceConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderServiceListingConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderStatisticsConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderLocationConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceRequestConfiguration());
            modelBuilder.ApplyConfiguration(new ProviderOfferConfiguration());
            modelBuilder.ApplyConfiguration(new BookingConfiguration());
            modelBuilder.ApplyConfiguration(new AvailabilitySlotConfiguration());
            modelBuilder.ApplyConfiguration(new ReviewConfiguration());
            modelBuilder.ApplyConfiguration(new ConversationConfiguration());
            modelBuilder.ApplyConfiguration(new MessageConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationConfiguration());
        }
    }
}
