# Content Moderation API Configuration Guide

## Overview
Your productive chat bot now includes comprehensive content moderation using:
1. **Azure OpenAI Built-in Content Filtering** - Automatically filters inappropriate prompts and completions
2. **Azure AI Content Safety API** (Optional) - Enhanced moderation with detailed severity ratings

## Features Implemented

### ✅ Input Moderation
- Checks user messages **before** sending to Azure OpenAI
- Blocks messages with high severity (≥4) for:
  - Hate speech
  - Self-harm content
  - Sexual content  
  - Violence

### ✅ Output Moderation  
- Monitors AI responses **after** generation
- Flags responses with moderate severity (≥2) for review
- Allows response to show but logs warning

### ✅ Built-in Azure OpenAI Filtering
- Automatically enabled via `ChatCompletionOptions`
- Handles content filter errors with specific error messages

## Setup Instructions

### Option 1: Azure OpenAI Built-in Filtering (Already Active)
**No additional setup required!** Azure OpenAI automatically filters content based on your resource's content filtering policies.

- Set in Azure Portal → Your OpenAI Resource → Content Filters
- Configure severity levels for each category
- Already integrated in your code

### Option 2: Enhanced Content Safety API (Optional)

#### Step 1: Create Azure Content Safety Resource
```bash
# Using Azure CLI
az cognitiveservices account create \
  --name your-content-safety \
  --resource-group your-resource-group \
  --kind ContentSafety \
  --sku S0 \
  --location eastus
```

Or create via [Azure Portal](https://portal.azure.com):
1. Search for "Content Safety"
2. Click "+ Create"
3. Fill in resource details
4. Click "Review + Create"

#### Step 2: Get Credentials
1. Go to your Content Safety resource in Azure Portal
2. Click "Keys and Endpoint" in the left menu
3. Copy:
   - **Endpoint URL** (e.g., `https://your-resource.cognitiveservices.azure.com/`)
   - **Key 1** or **Key 2**

#### Step 3: Update Configuration in Program.cs
```csharp
// Replace these placeholders with your actual values:
const string contentSafetyEndpoint = "https://your-content-safety-resource.cognitiveservices.azure.com/";
const string contentSafetyKey = "your-actual-api-key-here";
const bool enableContentModeration = true;  // Set to false to disable
```

## How It Works

### Severity Levels (0-7)
- **0-1**: Safe
- **2-3**: Low risk (flagged for monitoring)
- **4-5**: Medium risk (blocked for user input)
- **6-7**: High risk (blocked for user input)

### Content Categories
1. **Hate**: Attacks on identity, discrimination
2. **Self-Harm**: Content promoting self-injury
3. **Sexual**: Adult/inappropriate sexual content
4. **Violence**: Graphic violence or threats

### User Experience

**When inappropriate input is detected:**
```
You: [inappropriate message]
⚠️ Your message contains inappropriate content and cannot be processed.
Please rephrase your request.
```

**When content filter is triggered:**
```
You: [filtered content]
⚠️ Content filter triggered: The message contains inappropriate content.
Please rephrase your request to comply with content policy.
```

**When output is flagged:**
```
Assistant: [response text]
[Moderation: Response flagged for review]
```

## Configuration Options

### Adjust Sensitivity

**More Strict** (Block more content):
```csharp
// In input check section (line ~180)
bool isInappropriate = 
    (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Hate)?.Severity ?? 0) >= 2 ||  // Changed from 4
    // ... other categories
```

**More Lenient** (Block less content):
```csharp
bool isInappropriate = 
    (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Hate)?.Severity ?? 0) >= 6 ||  // Changed from 4
    // ... other categories
```

### Disable Moderation
```csharp
const bool enableContentModeration = false;
```

## Error Handling

The implementation includes robust error handling:
- Content Safety API failures won't crash the app
- Falls back to Azure OpenAI built-in filtering
- Clear error messages for users
- Warnings for administrators

## Testing

### Test with Safe Content:
```
You: How can I improve my productivity?
Assistant: [Normal response]
```

### Test with Inappropriate Content:
```
You: [inappropriate content - test carefully]
⚠️ Your message contains inappropriate content and cannot be processed.
```

## Compliance & Privacy

- Content Safety API processes text but **doesn't store it**
- All moderation happens in real-time
- Compliant with Azure's security and privacy standards
- Audit logs available in Azure Monitor

## Cost Considerations

### Azure OpenAI Built-in Filtering
- **Free** - Included with your Azure OpenAI deployment

### Azure Content Safety API Pricing
- **Free Tier**: 5,000 transactions/month
- **Paid**: ~$1 per 1,000 text records
- [Pricing Details](https://azure.microsoft.com/pricing/details/cognitive-services/content-safety/)

## Troubleshooting

### Content Safety Client Initialization Fails
- Check endpoint URL format
- Verify API key is correct
- Ensure Content Safety resource is in same region or accessible

### "Warning: Content moderation check failed"
- App continues with built-in Azure OpenAI filtering
- Check Azure Portal for Content Safety resource status
- Verify network connectivity

### All messages blocked
- Sensitivity might be too high
- Adjust threshold values (see Configuration Options)
- Check Azure OpenAI content filter settings in portal

## Support

For issues:
1. Check Azure Portal → Content Safety → Metrics
2. Review Azure OpenAI content filter logs
3. Contact Azure Support for quota/access issues

---

**Your chat bot is now protected with enterprise-grade content moderation! 🛡️**
