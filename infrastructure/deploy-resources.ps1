[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$ResourceGroupName = "rg-adx-demo",
    
    [Parameter(Mandatory = $false)]
    [string]$Location = "uksouth",
    
    [Parameter(Mandatory = $false)]
    [string]$ProjectName = "adxdemo"
)

# Ensure we're logged in to Azure
Write-Host "Checking Azure login status..." -ForegroundColor Yellow
try {
    $context = az account show --query "name" -o tsv 2>$null
    if ($LASTEXITCODE -ne 0) {
        throw "Not logged in"
    }
    Write-Host "✓ Logged in to Azure subscription: $context" -ForegroundColor Green
} catch {
    Write-Host "❌ Please login to Azure first:" -ForegroundColor Red
    Write-Host "az login" -ForegroundColor Cyan
    exit 1
}

# Register required Azure resource providers
Write-Host "`nRegistering required Azure resource providers..." -ForegroundColor Yellow
$requiredProviders = @("Microsoft.EventHub", "Microsoft.Kusto")

foreach ($provider in $requiredProviders) {
    Write-Host "Checking registration status for $provider..." -ForegroundColor Gray
    $registrationState = az provider show --namespace $provider --query "registrationState" -o tsv 2>$null
    
    if ($registrationState -ne "Registered") {
        Write-Host "Registering $provider..." -ForegroundColor Yellow
        az provider register --namespace $provider
        if ($LASTEXITCODE -ne 0) {
            Write-Host "❌ Failed to register $provider" -ForegroundColor Red
            exit 1
        }
        
        # Wait for registration to complete
        Write-Host "Waiting for $provider registration to complete..." -ForegroundColor Gray
        do {
            Start-Sleep 10
            $registrationState = az provider show --namespace $provider --query "registrationState" -o tsv 2>$null
            Write-Host "Registration state: $registrationState" -ForegroundColor Gray
        } while ($registrationState -eq "Registering")
        
        if ($registrationState -eq "Registered") {
            Write-Host "✓ $provider registered successfully" -ForegroundColor Green
        } else {
            Write-Host "❌ Failed to register $provider. State: $registrationState" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "✓ $provider already registered" -ForegroundColor Green
    }
}

# Create resource group if it doesn't exist
Write-Host "`nChecking resource group..." -ForegroundColor Yellow
$rgExists = az group exists --name $ResourceGroupName
if ($rgExists -eq "false") {
    Write-Host "Creating resource group: $ResourceGroupName" -ForegroundColor Yellow
    az group create --name $ResourceGroupName --location $Location
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Failed to create resource group" -ForegroundColor Red
        exit 1
    }
    Write-Host "✓ Resource group created successfully" -ForegroundColor Green
} else {
    Write-Host "✓ Resource group already exists" -ForegroundColor Green
}

# Deploy ARM template
Write-Host "`nDeploying Azure resources..." -ForegroundColor Yellow
Write-Host "This may take 10-15 minutes..." -ForegroundColor Gray

$deploymentName = "adx-demo-deployment-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
$templatePath = Join-Path $PSScriptRoot "arm-template.json"

$deployment = az deployment group create `
    --resource-group $ResourceGroupName `
    --name $deploymentName `
    --template-file $templatePath `
    --parameters projectName=$ProjectName location=$Location `
    --query "properties.outputs" `
    --output json

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Deployment failed" -ForegroundColor Red
    exit 1
}

# Parse outputs
$outputs = $deployment | ConvertFrom-Json
$eventHubNamespace = $outputs.eventHubNamespace.value
$eventHubName = $outputs.eventHubName.value
$kustoCluster = $outputs.kustoClusterName.value
$kustoClusterUri = $outputs.kustoClusterUri.value
$kustoDatabase = $outputs.kustoDatabaseName.value
$eventHubConnectionString = $outputs.eventHubConnectionString.value

Write-Host "`n✅ Deployment completed successfully!" -ForegroundColor Green
Write-Host "`n📋 Resource Information:" -ForegroundColor Cyan
Write-Host "Resource Group: $ResourceGroupName"
Write-Host "Event Hub Namespace: $eventHubNamespace"
Write-Host "Event Hub: $eventHubName"
Write-Host "ADX Cluster: $kustoCluster"
Write-Host "ADX Database: $kustoDatabase"
Write-Host "ADX Web UI: $kustoClusterUri"

# Save configuration for Event Producer
Write-Host "`n💾 Saving configuration..." -ForegroundColor Yellow
$configPath = Join-Path (Split-Path $PSScriptRoot -Parent) "src\EventProducer"
$configFile = Join-Path $configPath "appsettings.json"

# Create the EventProducer directory if it doesn't exist
if (!(Test-Path $configPath)) {
    New-Item -ItemType Directory -Path $configPath -Force | Out-Null
}

$config = @{
    "EventHub" = @{
        "ConnectionString" = $eventHubConnectionString
        "EventHubName" = $eventHubName
    }
    "Kusto" = @{
        "ClusterUri" = $kustoClusterUri
        "DatabaseName" = $kustoDatabase
    }
    "EventGeneration" = @{
        "EventsPerSecond" = 10
        "BatchSize" = 100
        "RunDurationMinutes" = 60
    }
} | ConvertTo-Json -Depth 3

$config | Out-File -FilePath $configFile -Encoding UTF8
Write-Host "✓ Configuration saved to: $configFile" -ForegroundColor Green

# Next steps
Write-Host "`n🚀 Next Steps:" -ForegroundColor Magenta
Write-Host "1. Configure ADX database schema:"
Write-Host "   - Open ADX Web UI: $kustoClusterUri" -ForegroundColor Cyan
Write-Host "   - Run scripts from: adx-setup\" -ForegroundColor Cyan
Write-Host ""
Write-Host "2. Build and run Event Producer:"
Write-Host "   cd src\EventProducer" -ForegroundColor Cyan
Write-Host "   dotnet restore" -ForegroundColor Cyan
Write-Host "   dotnet run" -ForegroundColor Cyan
Write-Host ""
Write-Host "3. Run demo queries from: adx-queries\" -ForegroundColor Cyan

# Wait for ADX cluster to be fully ready
Write-Host "`n⏳ Waiting for ADX cluster to be fully ready..." -ForegroundColor Yellow
Write-Host "This may take a few more minutes..." -ForegroundColor Gray

do {
    Start-Sleep 30
    $clusterState = az kusto cluster show --name $kustoCluster --resource-group $ResourceGroupName --query "state" -o tsv 2>$null
    Write-Host "Cluster state: $clusterState" -ForegroundColor Gray
} while ($clusterState -ne "Running")

Write-Host "✅ ADX cluster is ready!" -ForegroundColor Green
Write-Host "`nYou can now proceed with the database setup in the ADX Web UI." -ForegroundColor Yellow