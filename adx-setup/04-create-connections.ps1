# ========================================
# STEP 3 - Create Data Connections
# ========================================
# Run this AFTER creating tables and mappings

# Configuration - UPDATE THESE VALUES
$resourceGroupName = "rg-adx-demo"
$clusterName = "adxbkxmnuaueu7w2"
$eventHubNamespace = "adxdemo-ehns-bkxmnuaueu7w2"
$databaseName = "EcommerceAnalytics"
$eventHubName = "ecommerce-events"
$location = "uksouth"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Creating Event Hub Data Connections" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Clean up any existing connections
Write-Host "Removing existing data connections..." -ForegroundColor Yellow
$connections = @("orders-connection", "user-activity-connection", "payment-events-connection", "raw-events-connection")
foreach ($conn in $connections) {
    try {
        az kusto data-connection delete --cluster-name $clusterName --database-name $databaseName --data-connection-name $conn --resource-group $resourceGroupName --yes 2>$null
    } catch { }
}

# Get Event Hub resource ID
$eventHubResourceId = "/subscriptions/$(az account show --query id -o tsv)/resourceGroups/$resourceGroupName/providers/Microsoft.EventHub/namespaces/$eventHubNamespace/eventhubs/$eventHubName"

# Create consumer groups first
Write-Host "Creating consumer groups..." -ForegroundColor Green
$consumerGroups = @("orders-consumer", "activity-consumer", "payments-consumer")

foreach ($group in $consumerGroups) {
    Write-Host "Creating consumer group: $group" -ForegroundColor White
    try {
        az eventhubs eventhub consumer-group create --resource-group $resourceGroupName --namespace-name $eventHubNamespace --eventhub-name $eventHubName --name $group
        Write-Host "✓ Created consumer group: $group" -ForegroundColor Green
    } catch {
        Write-Host "- Consumer group $group may already exist" -ForegroundColor Yellow
    }
}

Write-Host "Creating data connections..." -ForegroundColor Green

# Orders data connection
Write-Host "Creating Orders connection..." -ForegroundColor White
az kusto data-connection event-hub create `
    --cluster-name $clusterName `
    --database-name $databaseName `
    --data-connection-name "orders-connection" `
    --resource-group $resourceGroupName `
    --location $location `
    --event-hub-resource-id $eventHubResourceId `
    --consumer-group "orders-consumer" `
    --table-name "Orders" `
    --data-format "JSON" `
    --mapping-rule-name "OrdersMapping"

if ($LASTEXITCODE -eq 0) { Write-Host "✓ Orders connection created" -ForegroundColor Green }

# UserActivity data connection
Write-Host "Creating UserActivity connection..." -ForegroundColor White
az kusto data-connection event-hub create `
    --cluster-name $clusterName `
    --database-name $databaseName `
    --data-connection-name "user-activity-connection" `
    --resource-group $resourceGroupName `
    --location $location `
    --event-hub-resource-id $eventHubResourceId `
    --consumer-group "activity-consumer" `
    --table-name "UserActivity" `
    --data-format "JSON" `
    --mapping-rule-name "UserActivityMapping"

if ($LASTEXITCODE -eq 0) { Write-Host "✓ UserActivity connection created" -ForegroundColor Green }

# PaymentEvents data connection
Write-Host "Creating PaymentEvents connection..." -ForegroundColor White
az kusto data-connection event-hub create `
    --cluster-name $clusterName `
    --database-name $databaseName `
    --data-connection-name "payment-events-connection" `
    --resource-group $resourceGroupName `
    --location $location `
    --event-hub-resource-id $eventHubResourceId `
    --consumer-group "payments-consumer" `
    --table-name "PaymentEvents" `
    --data-format "JSON" `
    --mapping-rule-name "PaymentEventsMapping"

if ($LASTEXITCODE -eq 0) { Write-Host "✓ PaymentEvents connection created" -ForegroundColor Green }

# Verify connections
Write-Host "`nVerifying data connections..." -ForegroundColor Cyan
az kusto data-connection list --cluster-name $clusterName --database-name $databaseName --resource-group $resourceGroupName --output table

Write-Host "`n========================================" -ForegroundColor Green
Write-Host "✓ Data connections setup complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host "Next: Start your EventProducer application" -ForegroundColor White
