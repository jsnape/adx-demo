# Azure Data Explorer E-commerce Analytics Demo

This demo showcases real-time e-commerce analytics using Azure Event Hubs and Azure Data Explorer (ADX). It generates realistic order and user activity events, streams them through Event Hubs, and provides real-time analytics with KQL queries.

## Architecture

```
Event Producer (C#) → Azure Event Hubs → Azure Data Explorer → KQL Analytics
```

## Demo Scenarios

- **Real-time Sales Dashboard**: Orders per minute, revenue trends
- **Customer Journey Analytics**: View-to-purchase conversion funnels  
- **Product Performance**: Top selling items, category analysis
- **Geographic Insights**: Sales distribution by region
- **Customer Segmentation**: Premium vs standard customer behavior
- **Operational Metrics**: Payment success rates, cart abandonment

## Quick Start

1. **Deploy Infrastructure**: Run the setup scripts in `/infrastructure`
2. **Start Event Generation**: Build and run the EventProducer application
3. **Run Analytics**: Execute the demo queries in `/adx-queries`
4. **View Dashboards**: Access the ADX web interface for visualizations

## Project Structure

```
adx-demo/
├── src/
│   └── EventProducer/          # C# event generation application
├── infrastructure/
│   ├── deploy-resources.ps1    # PowerShell deployment script
│   └── arm-template.json       # ARM template for Azure resources
├── adx-setup/
│   ├── create-database.kql     # Database and table creation
│   ├── setup-ingestion.kql     # Streaming ingestion configuration
│   └── data-mappings.kql       # Event data mappings
├── adx-queries/
│   ├── real-time-dashboard.kql # Live sales dashboard queries
│   ├── customer-analytics.kql  # Customer behavior analysis
│   └── product-insights.kql    # Product performance queries
├── docs/
│   ├── setup-guide.md          # Detailed setup instructions
│   └── demo-script.md          # Demo walkthrough script
└── README.md
```

## Prerequisites

- Azure subscription with contributor access
- Azure CLI installed and authenticated
- .NET 8.0 SDK
- PowerShell 7.0+

## Event Types

### Order Events
- Order placed, modified, cancelled, fulfilled
- Payment processing events
- Shipping updates

### User Activity Events  
- Product views and searches
- Cart interactions
- Session tracking
- Navigation patterns

## Sample Analytics

- **Revenue Trends**: Real-time and historical sales analysis
- **Conversion Funnel**: From product view to purchase completion
- **Customer Lifetime Value**: Segmentation and behavior analysis
- **Inventory Insights**: Product performance and demand patterns
- **Geographic Analysis**: Regional sales distribution and trends

## Getting Started

See [Setup Guide](docs/setup-guide.md) for detailed instructions.