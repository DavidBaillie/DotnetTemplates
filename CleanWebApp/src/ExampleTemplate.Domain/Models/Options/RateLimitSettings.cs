using System.ComponentModel.DataAnnotations;
using ExampleTemplate.Domain.Validation;

namespace ExampleTemplate.Domain.Models.Options;

/// <summary>
/// Configuration settings for API rate limiting.
/// </summary>
public sealed class RateLimitSettings
{
    /// <summary>
    /// The name of the policy.
    /// </summary>
    /// <remarks>
    /// 'global' is reserved for the global rate limit policy.
    /// </remarks>
    [NotEmptyString, Length(1, 128)]
    public string PolicyName { get; set; } = string.Empty;

    /// <summary>
    /// Whether rate limiting is enabled.
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Number of requests allowed per time window.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PermitLimit { get; set; } = -1;

    /// <summary>
    /// Time window in seconds for the rate limit.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int WindowSeconds { get; set; } = -1;

    /// <summary>
    /// Number of requests that can queue when limit is reached.
    /// </summary>
    [Range(0, 100)]
    public int QueueLimit { get; set; } = -1;
}