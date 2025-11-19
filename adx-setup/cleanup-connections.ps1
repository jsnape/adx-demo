# ========================================
# CLEANUP SCRIPT - Remove Data Connections
# ========================================
# Run this if you need to remove all data connections

# Configuration - UPDATE THESE VALUES
$resourceGroupName = "rg-adx-demo"
$clusterName = "adxbkxmnuaueu7w2"
$databaseName = "EcommerceAnalytics"
$eventHubNamespace = "adxdemo-ehns-bkxmnuaueu7w2"
$eventHubName = "ecommerce-events"

Write-Host "========================================" -ForegroundColor Red
Write-Host "Removing All Data Connections" -ForegroundColor Red
Write-Host "========================================" -ForegroundColor Red

# List existing connections
Write-Host "Current data connections:" -ForegroundColor Yellow
az kusto data-connection list --cluster-name $clusterName --database-name $databaseName --resource-group $resourceGroupName --output table

# Remove all connections
$connections = @("orders-connection", "user-activity-connection", "payment-events-connection", "raw-events-connection")

foreach ($conn in $connections) {
    Write-Host "Removing $conn..." -ForegroundColor Yellow
    try {
        az kusto data-connection delete --cluster-name $clusterName --database-name $databaseName --data-connection-name $conn --resource-group $resourceGroupName --yes
        Write-Host "✓ Removed $conn" -ForegroundColor Green
    } catch {
        Write-Host "- $conn not found or already removed" -ForegroundColor Gray
    }
}

# Verify cleanup
Write-Host "`nVerifying cleanup..." -ForegroundColor Cyan
$remaining = az kusto data-connection list --cluster-name $clusterName --database-name $databaseName --resource-group $resourceGroupName --query "length([*])" -o tsv

if ($remaining -eq "0") {
    Write-Host "✓ All data connections removed successfully!" -ForegroundColor Green
} else {
    Write-Host "⚠ $remaining data connections still exist" -ForegroundColor Yellow
    az kusto data-connection list --cluster-name $clusterName --database-name $databaseName --resource-group $resourceGroupName --output table
}

# Optional: Remove consumer groups (uncomment if needed)
Write-Host "`nOptionally removing consumer groups..." -ForegroundColor Yellow
$consumerGroups = @("orders-consumer", "activity-consumer", "payments-consumer")

foreach ($group in $consumerGroups) {
    Write-Host "Removing consumer group: $group" -ForegroundColor Yellow
    try {
        az eventhubs consumergroup delete --resource-group $resourceGroupName --namespace-name $eventHubNamespace --eventhub-name $eventHubName --name $group
        Write-Host "✓ Removed consumer group: $group" -ForegroundColor Green
    } catch {
        Write-Host "- Consumer group $group not found or already removed" -ForegroundColor Gray
    }
}
