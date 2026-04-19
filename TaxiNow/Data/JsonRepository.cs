using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Repositories;

public class JsonRepository<T> : IRepository<T>
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Filsti kan ikke være tom.");

        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        EnsureFileExists();
    }

    public List<T> GetAll()
    {
        string json = File.ReadAllText(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        List<T>? items = JsonSerializer.Deserialize<List<T>>(json, _options);
        return items ?? new List<T>();
    }

    public void SaveAll(List<T> items)
    {
        string json = JsonSerializer.Serialize(items, _options);
        File.WriteAllText(_filePath, json);
    }

    public void Add(T item)
    {
        List<T> items = GetAll();
        items.Add(item);
        SaveAll(items);
    }

    private void EnsureFileExists()
    {
        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public T? GetBy(Func<T, bool> predicate)
    {
        return GetAll().FirstOrDefault(predicate);
    }
}