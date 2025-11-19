using EventProducer.Models;
using System.Text.Json;

namespace EventProducer.Services;

public class EventGeneratorService
{
    private readonly Random _random = new();
    private readonly string[] _countries = { "US", "CA", "GB", "DE", "FR", "AU", "JP", "BR" };
    private readonly string[] _usStates = { "CA", "NY", "TX", "FL", "IL", "PA", "OH", "GA", "NC", "MI" };
    private readonly string[] _cities = { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego", "Dallas", "San Jose" };
    private readonly string[] _categories = { "electronics", "clothing", "books", "home-garden", "sports", "toys", "automotive", "health-beauty" };
    private readonly string[] _paymentMethods = { "credit_card", "debit_card", "paypal", "apple_pay", "google_pay", "bank_transfer" };
    private readonly string[] _sources = { "web", "mobile_app", "tablet", "api" };
    private readonly string[] _referrers = { "google_search", "facebook", "instagram", "email", "direct", "affiliate", "youtube" };
    private readonly string[] _customerSegments = { "premium", "standard", "new", "vip" };
    private readonly string[] _orderStatuses = { "placed", "confirmed", "processing", "shipped", "delivered", "cancelled" };
    private readonly string[] _paymentStatuses = { "success", "failed", "pending", "declined", "timeout" };

    private readonly Dictionary<string, decimal> _productPrices = new()
    {
        { "PROD-001", 29.99m }, { "PROD-002", 199.99m }, { "PROD-003", 49.99m }, { "PROD-004", 15.99m },
        { "PROD-005", 89.99m }, { "PROD-006", 299.99m }, { "PROD-007", 12.99m }, { "PROD-008", 159.99m },
        { "PROD-009", 39.99m }, { "PROD-010", 79.99m }, { "PROD-011", 249.99m }, { "PROD-012", 19.99m }
    };

    public OrderEvent GenerateOrderEvent()
    {
        var customerId = $"CUST-{_random.Next(1000, 9999):D4}";
        var orderId = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{_random.Next(100000, 999999)}";
        var country = _countries[_random.Next(_countries.Length)];
        var items = GenerateOrderItems();
        
        return new OrderEvent
        {
            EventType = "order_placed",
            Timestamp = DateTime.UtcNow,
            OrderId = orderId,
            CustomerId = customerId,
            CustomerSegment = _customerSegments[_random.Next(_customerSegments.Length)],
            TotalAmount = items.Sum(i => i.Price * i.Quantity),
            Currency = "USD",
            PaymentMethod = _paymentMethods[_random.Next(_paymentMethods.Length)],
            ShippingAddress = new ShippingAddress
            {
                Country = country,
                State = country == "US" ? _usStates[_random.Next(_usStates.Length)] : "",
                City = _cities[_random.Next(_cities.Length)]
            },
            Source = _sources[_random.Next(_sources.Length)],
            Items = items,
            Status = _orderStatuses[_random.Next(_orderStatuses.Length)]
        };
    }

    public UserActivityEvent GenerateUserActivityEvent()
    {
        var eventTypes = new[] { "product_viewed", "search_performed", "cart_updated", "checkout_started", "page_viewed" };
        var productIds = _productPrices.Keys.ToArray();
        var productId = productIds[_random.Next(productIds.Length)];
        
        return new UserActivityEvent
        {
            EventType = eventTypes[_random.Next(eventTypes.Length)],
            Timestamp = DateTime.UtcNow,
            SessionId = $"SESS-{_random.Next(100000, 999999)}",
            CustomerId = $"CUST-{_random.Next(1000, 9999):D4}",
            ProductId = productId,
            Category = _categories[_random.Next(_categories.Length)],
            Price = _productPrices[productId],
            ViewDurationSeconds = _random.Next(5, 300),
            Source = _sources[_random.Next(_sources.Length)],
            Referrer = _referrers[_random.Next(_referrers.Length)],
            SearchQuery = GenerateSearchQuery(),
            CartValue = (decimal)(_random.NextDouble() * 500)
        };
    }

    public PaymentEvent GeneratePaymentEvent()
    {
        var orderId = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{_random.Next(100000, 999999)}";
        var status = _paymentStatuses[_random.Next(_paymentStatuses.Length)];
        
        return new PaymentEvent
        {
            EventType = "payment_processed",
            Timestamp = DateTime.UtcNow,
            OrderId = orderId,
            CustomerId = $"CUST-{_random.Next(1000, 9999):D4}",
            PaymentMethod = _paymentMethods[_random.Next(_paymentMethods.Length)],
            Amount = (decimal)(_random.NextDouble() * 500 + 10),
            Currency = "USD",
            Status = status,
            ProcessingTimeMs = _random.Next(100, 5000),
            FailureReason = status == "failed" || status == "declined" ? "Insufficient funds" : "",
            TransactionId = $"TXN-{Guid.NewGuid():N}"[..12]
        };
    }

    private List<OrderItem> GenerateOrderItems()
    {
        var itemCount = _random.Next(1, 5);
        var items = new List<OrderItem>();
        var productIds = _productPrices.Keys.ToArray();

        for (int i = 0; i < itemCount; i++)
        {
            var productId = productIds[_random.Next(productIds.Length)];
            if (!items.Any(x => x.ProductId == productId)) // Avoid duplicates
            {
                items.Add(new OrderItem
                {
                    ProductId = productId,
                    Category = _categories[_random.Next(_categories.Length)],
                    Price = _productPrices[productId],
                    Quantity = _random.Next(1, 4)
                });
            }
        }

        return items.Any() ? items : new List<OrderItem> 
        { 
            new() { 
                ProductId = productIds[0], 
                Category = _categories[0], 
                Price = _productPrices[productIds[0]], 
                Quantity = 1 
            } 
        };
    }

    private string GenerateSearchQuery()
    {
        var queries = new[] { "laptop", "smartphone", "headphones", "shoes", "dress", "book", "camera", "watch", "tablet", "speakers" };
        return _random.Next(10) < 3 ? queries[_random.Next(queries.Length)] : ""; // 30% chance of having search query
    }
}