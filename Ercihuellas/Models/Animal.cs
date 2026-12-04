using System;
using System.Text.Json.Serialization;

namespace Ercihuellas.Models;

public class Animal
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; }

    public override string ToString()
    {
        return Nombre;
    }
}