# ADX E-commerce Demo Script

## Demo Overview (5 minutes)

This demo showcases real-time e-commerce analytics using Azure Event Hubs and Azure Data Explorer to analyze customer behavior, sales trends, and business metrics.

## Demo Flow

### 1. Introduction (1 minute)

"Today I'll show you how Azure Data Explorer can provide real-time insights into e-commerce operations. We have a simulated online store generating orders, user activity, and payment events that flow through Event Hubs into ADX for instant analysis."

**Show Architecture Diagram**
- Event Producer (C#) → Event Hubs → Azure Data Explorer → Analytics

### 2. Event Generation (2 minutes)

**Start the Event Producer**
```powershell
cd src\EventProducer
dotnet run
```

"This application simulates a busy e-commerce site generating:"
- Order events (placed, modified, cancelled, fulfilled)
- User activity (product views, searches, cart actions)
- Payment events (attempts, successes, failures)
- Geographic distribution across multiple countries

**Show Console Output**
- Point out different event types
- Highlight realistic business scenarios
- Mention events flowing to Event Hub in real-time

### 3. Real-time Analytics (2 minutes)

**Open ADX Web Interface**
Navigate to your ADX cluster web interface.

**Query 1: Real-time Sales Dashboard**
```kql
// Live orders in the last 5 minutes
Orders
| where ingestion_time() > ago(5m)
| summarize 
    TotalOrders = count(),
    TotalRevenue = sum(TotalAmount),
    AvgOrderValue = avg(TotalAmount)
| extend Timestamp = now()
```

**Query 2: Geographic Sales Distribution**
```kql
// Orders by country in the last hour
Orders
| where ingestion_time() > ago(1h)
| summarize 
    Orders = count(),
    Revenue = sum(TotalAmount)
    by Country = ShippingCountry
| order by Revenue desc
```

**Query 3: Customer Journey Analysis**
```kql
// Conversion funnel from views to purchases
let timeWindow = 1h;
let views = UserActivity 
    | where ingestion_time() > ago(timeWindow)
    | where EventType == "product_viewed"
    | summarize UniqueViewers = dcount(CustomerId);
let orders = Orders 
    | where ingestion_time() > ago(timeWindow)
    | summarize UniqueBuyers = dcount(CustomerId);
print 
    ProductViews = toscalar(views),
    Orders = toscalar(orders),
    ConversionRate = round(toscalar(orders) * 100.0 / toscalar(views), 2)
```

## Key Points to Highlight

### Technical Capabilities
- **Sub-second Latency**: Data appears in ADX within 30-60 seconds
- **Streaming Ingestion**: No batch processing delays
- **Scalability**: Handles millions of events per second
- **Rich Analytics**: Complex queries with KQL

### Business Value
- **Real-time Decisions**: Immediate insights into customer behavior
- **Operational Efficiency**: Monitor payment success, detect issues
- **Customer Experience**: Understand user journeys and pain points
- **Revenue Optimization**: Track sales trends and product performance

## Interactive Elements

### Live Queries to Run
1. **Top Products**: Show which items are selling right now
2. **Payment Failures**: Monitor transaction issues in real-time
3. **Customer Segments**: Compare premium vs standard customer behavior
4. **Seasonal Trends**: Demonstrate time-series analysis capabilities

### Audience Q&A Scenarios

**"How fast is the data available?"**
- Show ingestion_time() vs event timestamp
- Demonstrate sub-second query performance

**"Can it handle high volume?"**
- Explain Event Hub partitioning
- Discuss ADX scaling capabilities
- Show batch vs streaming ingestion trade-offs

**"What about data retention and costs?"**
- Explain ADX data lifecycle policies
- Discuss hot vs cold storage
- Compare to traditional data warehousing

**"How do you handle schema changes?"**
- Show data mapping flexibility
- Demonstrate column additions
- Explain backward compatibility

## Closing (1 minute)

"Azure Data Explorer transforms how businesses analyze operational data by providing:
- Real-time insights with sub-second latency
- Powerful analytics with KQL
- Seamless integration with existing Azure services
- Cost-effective scaling from gigabytes to petabytes"

**Next Steps:**
- Explore more complex scenarios
- Integrate with Power BI for executive dashboards
- Set up alerting for business-critical metrics
- Extend to additional data sources

## Backup Demos

### If Live Demo Fails
- Use pre-recorded queries with sample data
- Show ADX web interface features
- Demonstrate KQL syntax and capabilities
- Walk through architecture benefits

### Extended Demo Options
- **Machine Learning**: Anomaly detection on sales data
- **Time Series**: Forecasting and trend analysis  
- **Geospatial**: Map visualizations with customer locations
- **Advanced Analytics**: Cohort analysis and customer lifetime value