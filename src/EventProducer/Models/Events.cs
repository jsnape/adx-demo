using System.Text.Json.Serialization;

namespace EventProducer.Models;

public record OrderEvent
{
    [JsonPropertyName("eventType")]
    public string EventType { get; init; } = "";
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }
    
    [JsonPropertyName("orderId")]
    public string OrderId { get; init; } = "";
    
    [JsonPropertyName("customerId")]
    public string CustomerId { get; init; } = "";
    
    [JsonPropertyName("customerSegment")]
    public string CustomerSegment { get; init; } = "";
    
    [JsonPropertyName("totalAmount")]
    public decimal TotalAmount { get; init; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "USD";
    
    [JsonPropertyName("paymentMethod")]
    public string PaymentMethod { get; init; } = "";
    
    [JsonPropertyName("shippingAddress")]
    public ShippingAddress ShippingAddress { get; init; } = new();
    
    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
    
    [JsonPropertyName("items")]
    public List<OrderItem> Items { get; init; } = new();
    
    [JsonPropertyName("status")]
    public string Status { get; init; } = "";
}

public record ShippingAddress
{
    [JsonPropertyName("country")]
    public string Country { get; init; } = "";
    
    [JsonPropertyName("state")]
    public string State { get; init; } = "";
    
    [JsonPropertyName("city")]
    public string City { get; init; } = "";
}

public record OrderItem
{
    [JsonPropertyName("productId")]
    public string ProductId { get; init; } = "";
    
    [JsonPropertyName("category")]
    public string Category { get; init; } = "";
    
    [JsonPropertyName("price")]
    public decimal Price { get; init; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}

public record UserActivityEvent
{
    [JsonPropertyName("eventType")]
    public string EventType { get; init; } = "";
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }
    
    [JsonPropertyName("sessionId")]
    public string SessionId { get; init; } = "";
    
    [JsonPropertyName("customerId")]
    public string CustomerId { get; init; } = "";
    
    [JsonPropertyName("productId")]
    public string ProductId { get; init; } = "";
    
    [JsonPropertyName("category")]
    public string Category { get; init; } = "";
    
    [JsonPropertyName("price")]
    public decimal Price { get; init; }
    
    [JsonPropertyName("viewDurationSeconds")]
    public int ViewDurationSeconds { get; init; }
    
    [JsonPropertyName("source")]
    public string Source { get; init; } = "";
    
    [JsonPropertyName("referrer")]
    public string Referrer { get; init; } = "";
    
    [JsonPropertyName("searchQuery")]
    public string SearchQuery { get; init; } = "";
    
    [JsonPropertyName("cartValue")]
    public decimal CartValue { get; init; }
}

public record PaymentEvent
{
    [JsonPropertyName("eventType")]
    public string EventType { get; init; } = "";
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }
    
    [JsonPropertyName("orderId")]
    public string OrderId { get; init; } = "";
    
    [JsonPropertyName("customerId")]
    public string CustomerId { get; init; } = "";
    
    [JsonPropertyName("paymentMethod")]
    public string PaymentMethod { get; init; } = "";
    
    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "USD";
    
    [JsonPropertyName("status")]
    public string Status { get; init; } = "";
    
    [JsonPropertyName("processingTimeMs")]
    public int ProcessingTimeMs { get; init; }
    
    [JsonPropertyName("failureReason")]
    public string FailureReason { get; init; } = "";
    
    [JsonPropertyName("transactionId")]
    public string TransactionId { get; init; } = "";
}