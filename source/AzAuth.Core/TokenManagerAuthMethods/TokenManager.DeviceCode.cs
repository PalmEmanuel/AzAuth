using Azure.Core;
using Azure.Identity;
using System.Collections.Concurrent;

namespace PipeHow.AzAuth;

internal static partial class TokenManager
{
    /// <summary>
    /// Gets token using a device code.
    /// </summary>
    internal static async Task<AzToken> GetTokenDeviceCodeAsync(
        string resource,
        string[] scopes,
        string? claims,
        string? clientId,
        string? tenantId,
        string? tokenCache,
        string rootDir,
        int timeoutSeconds,
        bool useUnprotectedTokenCache,
        BlockingCollection<string> loggingQueue,
        CancellationToken cancellationToken)
    {
        var fullScopes = scopes.Select(s => $"{resource.TrimEnd('/')}/{s}").ToArray();
        var tokenRequestContext = new TokenRequestContext(fullScopes, null, claims, tenantId);

        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        linkedSource.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        var combinedToken = linkedSource.Token;

        if (tokenCache != null)
        {
            return await CacheManager.GetTokenDeviceCodeAsync(tokenCache, rootDir, clientId, tenantId, fullScopes, claims, useUnprotectedTokenCache, loggingQueue, combinedToken);
        }

        try
        {
            combinedToken.ThrowIfCancellationRequested();
            var deviceCredential = new DeviceCodeCredential(new DeviceCodeCredentialOptions
            {
                ClientId = clientId,
                // Only AuthenticateAsync may prompt, never a later non-interactive request.
                DisableAutomaticAuthentication = true,
                DeviceCodeCallback = (info, token) =>
                {
                    loggingQueue.Add(info.Message, token);
                    return Task.CompletedTask;
                }
            });
            await deviceCredential.AuthenticateAsync(tokenRequestContext, combinedToken);
            credential = deviceCredential;
            previousClientId = clientId;
            return await GetTokenAsync(tokenRequestContext, combinedToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException($"Login timed out after {timeoutSeconds} seconds, configured by the TimeoutSeconds parameter.", ex);
        }
    }
}