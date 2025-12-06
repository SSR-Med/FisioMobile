namespace FisioMobile.Core.Entities;

using System.Text.Json;

public class Parametro
{
    public required string Key { get; set; }
    public required JsonElement Value { get; set; }
}