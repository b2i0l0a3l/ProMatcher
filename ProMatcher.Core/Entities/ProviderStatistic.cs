using System;
using System.Collections.Generic;
using System.Text;

namespace ProMatcher.Core.Entities
{
    public class ProviderStatistics
    {
        public Guid ProviderId { get; set; }

        public int TotalBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }

        public decimal CompletionRate { get; set; }
        public decimal CancellationRate { get; set; }

        public int TotalReviews { get; set; }
        public decimal AverageRating { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public ProviderProfile Provider { get; set; } = null!;
    }
}
