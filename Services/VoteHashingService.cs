using System.Security.Cryptography;
using System.Text;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace PinionVoting.API.Services;

public class VoteHashingService : IVoteHashingService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<VoteHashingService> _logger;
    private string? _cachedSalt;

    public VoteHashingService(IConfiguration configuration, ILogger<VoteHashingService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> GenerateVoteHashAsync(Guid userId, int billId)
    {
        var salt = await GetSaltAsync();
        var dataToHash = $"{userId}|{billId}|{salt}";
        
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dataToHash));
        return Convert.ToHexString(hashBytes);
    }

    public async Task<bool> VerifyVoteHashAsync(string voteHash, Guid userId, int billId)
    {
        var computedHash = await GenerateVoteHashAsync(userId, billId);
        return string.Equals(voteHash, computedHash, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<string> GetSaltAsync()
    {
        if (_cachedSalt != null)
            return _cachedSalt;

        var keyVaultUrl = _configuration["Azure:KeyVault:VaultUrl"];
        var secretName = _configuration["Azure:KeyVault:VoteSaltSecretName"] ?? "VoteSalt";
        
        if (string.IsNullOrEmpty(keyVaultUrl))
        {
            _logger.LogWarning("Key Vault URL not configured. Using fallback salt (NOT FOR PRODUCTION!)");
            _cachedSalt = _configuration["VoteHashSalt"] ?? "FALLBACK-SALT-FOR-DEVELOPMENT-ONLY";
            return _cachedSalt;
        }

        try
        {
            var client = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
            var secret = await client.GetSecretAsync(secretName);
            _cachedSalt = secret.Value.Value;
            _logger.LogInformation("Vote salt retrieved from Azure Key Vault");
            return _cachedSalt;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve salt from Key Vault. Falling back to configuration.");
            _cachedSalt = _configuration["VoteHashSalt"] ?? throw new InvalidOperationException("Vote hash salt not configured");
            return _cachedSalt;
        }
    }
}
