# AI Service Configuration

This document describes how to configure the AI service for different environments.

## Development Environment

For development, API keys are stored using .NET User Secrets to keep them secure and out of source control.

### Setup User Secrets

1. Navigate to the TaskManager.API project directory
2. Initialize user secrets (if not already done):
   ```bash
   dotnet user-secrets init
   ```

3. Set your OpenAI API key:
   ```bash
   dotnet user-secrets set "AiService:ApiKey" "your-actual-openai-api-key"
   ```

4. Set your Hugging Face API key (optional):
   ```bash
   dotnet user-secrets set "AiService:AlternativeApiKey" "your-actual-huggingface-api-key"
   ```

### View Current Secrets

To see what secrets are currently configured:
```bash
dotnet user-secrets list
```

## Production Environment

For production deployments, use environment variables to configure API keys:

### Environment Variables

Set the following environment variables:

```bash
# Primary OpenAI API Key
export AiService__ApiKey="your-production-openai-api-key"

# Alternative Hugging Face API Key (optional)
export AiService__AlternativeApiKey="your-production-huggingface-api-key"

# Override provider if needed
export AiService__Provider="OpenAI"
```

### Docker Environment

If using Docker, you can pass environment variables:

```bash
docker run -e AiService__ApiKey="your-api-key" your-app-image
```

Or use a `.env` file with docker-compose:

```yaml
# docker-compose.yml
version: '3.8'
services:
  taskmanager-api:
    image: taskmanager-api
    environment:
      - AiService__ApiKey=${OPENAI_API_KEY}
      - AiService__AlternativeApiKey=${HUGGINGFACE_API_KEY}
```

## Configuration Options

The following configuration options are available in `appsettings.json`:

| Setting | Description | Default | Required |
|---------|-------------|---------|----------|
| `Provider` | AI service provider ("OpenAI" or "HuggingFace") | "OpenAI" | Yes |
| `ApiKey` | Primary API key | "" | Yes |
| `BaseUrl` | API base URL | "https://api.openai.com/v1" | Yes |
| `Model` | AI model to use | "gpt-3.5-turbo" | Yes |
| `MaxTokens` | Maximum tokens in response | 150 | No |
| `Temperature` | Response creativity (0.0-2.0) | 0.7 | No |
| `TimeoutSeconds` | Request timeout | 30 | No |
| `MaxRetries` | Maximum retry attempts | 3 | No |
| `EnableFallback` | Enable fallback service | true | No |
| `AlternativeProvider` | Alternative provider name | "HuggingFace" | No |
| `AlternativeApiKey` | Alternative API key | "" | No |
| `AlternativeBaseUrl` | Alternative API base URL | "https://api-inference.huggingface.co" | No |

## Configuration Validation

The application validates configuration at startup and logs any issues. If validation fails:

1. Check the application logs for specific error messages
2. Verify API keys are properly set
3. Ensure all required configuration values are present
4. The application will use fallback mode if AI services are misconfigured

## Security Best Practices

1. **Never commit API keys to source control**
2. **Use different API keys for different environments**
3. **Rotate API keys regularly**
4. **Monitor API usage and set up alerts**
5. **Use least-privilege access for API keys**
6. **Store production keys in secure key management systems (Azure Key Vault, AWS Secrets Manager, etc.)**

## Troubleshooting

### Common Issues

1. **"Primary API key is not configured"**
   - Ensure you've set the API key in user secrets (dev) or environment variables (prod)
   - Verify the key is not the placeholder value

2. **"AI Service configuration validation failed"**
   - Check application logs for specific validation errors
   - Verify all required configuration values are present

3. **API calls failing with authentication errors**
   - Verify your API key is valid and has sufficient quota
   - Check that the API key matches the configured provider

### Getting API Keys

- **OpenAI**: Visit https://platform.openai.com/api-keys
- **Hugging Face**: Visit https://huggingface.co/settings/tokens