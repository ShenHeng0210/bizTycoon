using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Infrastructure;

public class JsonSaveService : ISaveService
{
    private readonly string _saveFilePath;
    private readonly JsonSerializerOptions _options;

    public JsonSaveService(string saveFilePath)
    {
        _saveFilePath = saveFilePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };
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
        var state = JsonSerializer.Deserialize<SaveState>(json, _options) ?? new SaveState();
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

        var json = JsonSerializer.Serialize(state, _options);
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
        var json = JsonSerializer.Serialize(state, _options);
        state.IntegrityHash = previous;

        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(json));
        return BitConverter.ToString(bytes).Replace("-", string.Empty);
    }
}
