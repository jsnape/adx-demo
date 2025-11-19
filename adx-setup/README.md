# ADX Setup Guide

## Execution Order

Follow these steps in **EXACT ORDER** to set up your ADX demo:

### Prerequisites
- Azure CLI installed and logged in
- ADX cluster and Event Hub already deployed
- ADX Web UI access to your cluster

### Step 1: Clean Database (Optional)
If you have existing configuration, run cleanup first:

```bash
# In ADX Web UI, run:
01-cleanup-database.kql
```

### Step 2: Create Tables
```bash
# In ADX Web UI, run:
02-create-tables.kql
```

### Step 3: Create Mappings  
```bash
# In ADX Web UI, run:
03-create-mappings.kql
```

### Step 4: Create Data Connections
```powershell
# In PowerShell terminal, update the variables in the script then run:
.\04-create-connections.ps1
```

### Step 5: Start Event Producer
```powershell
# Navigate to EventProducer and start generating events:
cd src\EventProducer
dotnet run
```

### Step 6: Verify Data Flow
```bash
# In ADX Web UI, check if data is arriving:
Orders | count
UserActivity | count  
PaymentEvents | count
```

## Troubleshooting

### If you need to reset everything:
1. Run `cleanup-connections.ps1` 
2. Run `01-cleanup-database.kql`
3. Start over from Step 2

### If connections fail:
- Check your resource names in `04-create-connections.ps1`
- Ensure Event Hub and ADX cluster are in same region
- Verify Azure CLI is logged in: `az account show`

### If no data appears:
- Check EventProducer is running and sending events
- Check ingestion failures: `.show ingestion failures`
- Verify mappings exist: `.show tables | where TableName has "Mapping"`

## File Summary

| File | Purpose | Run Where |
|------|---------|-----------|
| `01-cleanup-database.kql` | Remove all existing tables/mappings | ADX Web UI |
| `02-create-tables.kql` | Create fresh database tables | ADX Web UI |
| `03-create-mappings.kql` | Create JSON ingestion mappings | ADX Web UI |
| `04-create-connections.ps1` | Create Event Hub data connections | PowerShell |
| `cleanup-connections.ps1` | Remove all data connections | PowerShell |

## Key Points

- **One table per event type**: Orders, UserActivity, PaymentEvents
- **One data connection per table**: Uses separate consumer groups
- **Table property routing**: EventProducer sets `Table` property to route events
- **Clean separation**: No schema conflicts between event types

This simplified approach eliminates the complexity of mixed routing and schema conflicts.
