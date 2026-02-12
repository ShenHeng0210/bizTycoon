#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Infrastructure
{

public class JsonSaveService : ISaveService
{
    private static readonly DataContractJsonSerializer Serializer = new DataContractJsonSerializer(typeof(SaveState));
    private readonly string _saveFilePath;

    public JsonSaveService(string saveFilePath)
    {
        _saveFilePath = saveFilePath;
    }

    public SaveState Load()
    {
        if (!File.Exists(_saveFilePath))
        {
            return new SaveState
            {
                Version = GameConstants.SaveVersion,
                LastUtcUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            };
        }

        var json = File.ReadAllText(_saveFilePath);
        var state = DeserializeState(json);
        var validation = Validate(state);
        if (!validation.IsValid)
        {
            throw new InvalidOperationException($"Save validation failed: {validation.Message}");
        }

        return state;
    }

    public void Save(SaveState state)
    {
        state.Version = GameConstants.SaveVersion;
        state.LastUtcUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        state.IntegrityHash = string.Empty;
        state.IntegrityHash = ComputeHash(state);

        var folder = Path.GetDirectoryName(_saveFilePath);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var json = SerializeState(state);
        File.WriteAllText(_saveFilePath, json);
    }

    public SaveValidationResult Validate(SaveState state)
    {
        if (state.Version <= 0)
        {
            return new SaveValidationResult
            {
                IsValid = false,
                Message = "Invalid save version.",
            };
        }

        var expectedHash = state.IntegrityHash ?? string.Empty;
        var actualHash = ComputeHash(state);
        var isValid = string.Equals(expectedHash, actualHash, StringComparison.Ordinal);
        return new SaveValidationResult
        {
            IsValid = isValid,
            Message = isValid ? "OK" : "Integrity hash mismatch.",
        };
    }

    private string ComputeHash(SaveState state)
    {
        var previous = state.IntegrityHash;
        state.IntegrityHash = string.Empty;
        var json = SerializeState(state);
        state.IntegrityHash = previous;

        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(json));
        return BitConverter.ToString(bytes).Replace("-", string.Empty);
    }

    private static string SerializeState(SaveState state)
    {
        state = EnsureInitialized(state);
        using var stream = new MemoryStream();
        Serializer.WriteObject(stream, state);
        stream.Position = 0;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static SaveState DeserializeState(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return EnsureInitialized(new SaveState());
        }

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var state = Serializer.ReadObject(stream) as SaveState;
        return EnsureInitialized(state);
    }

    private static SaveState EnsureInitialized(SaveState? state)
    {
        state ??= new SaveState();
        state.Player ??= new PlayerState();
        state.Businesses ??= new List<OwnedBusinessState>();
        state.Properties ??= new List<PropertyState>();
        state.Loans ??= new List<LoanState>();
        state.Portfolio ??= new List<PortfolioPosition>();
        state.Reputation ??= new ReputationState();
        state.Economy ??= new EconomyState();
        state.Goals ??= new GoalState();
        state.Monetization ??= new MonetizationState();
        state.IntegrityHash ??= string.Empty;
        state.Economy.ActiveEvents ??= new List<ActiveEventState>();
        state.Economy.Market ??= new List<MarketAssetState>();
        return state;
    }
}
}



