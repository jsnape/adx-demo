# ADX E-commerce Demo Setup Guide

## Overview

This guide walks you through setting up the Azure Data Explorer e-commerce analytics demo from scratch.

## Prerequisites

- **Azure Subscription**: With contributor or owner access
- **Azure CLI**: Version 2.50.0 or later
- **.NET SDK**: Version 8.0 or later
- **PowerShell**: Version 7.0 or later

## Step 1: Verify Prerequisites

```powershell
# Check Azure CLI
az --version

# Check .NET SDK
dotnet --version

# Check PowerShell version
$PSVersionTable.PSVersion

# Login to Azure
az login
az account show
```

## Step 2: Deploy Azure Infrastructure

The deployment script will create:
- **Event Hub Namespace** (Standard tier)
- **Event Hub** with 4 partitions
- **Azure Data Explorer Cluster** (Dev/Test tier)
- **ADX Database** for e-commerce events

```powershell
cd infrastructure
.\deploy-resources.ps1 -ResourceGroupName "rg-adx-demo" -Location "eastus"
```

## Step 3: Configure Azure Data Explorer

Run the KQL scripts to set up the database schema:

```powershell
# Navigate to ADX setup folder
cd ..\adx-setup

# Scripts to run in order:
# 01-cleanup-database.kql
# 02-create-tables           - Creates database and tables
# 03-create-mappings         - Configures import mappings
# 04-create-connections.ps1  - Configures Event hub connections
```

## Step 4: Build Event Producer Application

```powershell
cd ..\src\EventProducer
dotnet restore
dotnet build
```

## Step 5: Configure Connection Strings

Update the connection strings in the EventProducer configuration:

1. Get Event Hub connection string from Azure portal
2. Get ADX cluster URI from Azure portal
3. Update `appsettings.Development.json` with the values

## Step 6: Run the Demo

```powershell
# Start event generation
cd src\EventProducer
dotnet run

# In another terminal, run demo queries
# Open ADX web interface and execute queries from adx-queries folder
```

## Expected Results

- Events flowing into Event Hub (visible in Azure portal metrics)
- Data appearing in ADX tables within 30-60 seconds
- Real-time dashboards showing live data
- KQL queries returning analytical insights

## Troubleshooting

### Common Issues

1. **Authentication Errors**
   - Ensure you're logged into Azure CLI
   - Check resource group permissions

2. **Streaming Ingestion Not Working**
   - Verify streaming ingestion is enabled on ADX cluster
   - Check data mapping configuration
   - Validate Event Hub connection string

3. **No Data in Tables**
   - Check Event Hub metrics for incoming messages
   - Verify ADX ingestion status
   - Review error logs in EventProducer application

4. **Performance Issues**
   - Monitor Event Hub throughput units
   - Check ADX cluster capacity
   - Adjust event generation rate

### Useful Commands

```powershell
# Check Event Hub metrics
az eventhubs eventhub show --resource-group rg-adx-demo --namespace-name [namespace] --name ecommerce-events

# Check ADX cluster status
az kusto cluster show --resource-group rg-adx-demo --name [cluster-name]

# View recent ingestion status
# (Run in ADX web interface)
.show ingestion failures | take 10
```

## Next Steps

- Explore the sample KQL queries in `/adx-queries`
- Customize event generation parameters
- Build custom dashboards in ADX or Power BI
- Extend with additional event types

## Resource Cleanup

When finished with the demo:

```powershell
az group delete --name rg-adx-demo --yes --no-wait
```

This will delete all resources and stop any ongoing charges.
