using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;

namespace MDMX_MaskCreator;

/// <summary>
/// Class file that contains
/// </summary>
public class PatchEntry
{
    //required
    public int Universe { get; set; }
    public int Channel { get; set; }
    public string Fixture { get; set; }         // matches DmxFixture.Name
    public int Alignment { get; set; }
    
    // sorta required, but also optional
    public string Location { get; set; }
    public int? FixtureNumber { get; set; }     // nullable, often empty
    
    //optional
    public string? SafeToPatch { get; set; }     // "Yes - Locked", "wip"
    public string? Notes { get; set; }
    
    public static List<PatchEntry> ParsePatch(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        
        csv.Read();
        csv.ReadHeader();
        
        var entries = new List<PatchEntry>();

        int lastUniverse = 0;
        
        while (csv.Read())
        {
            if (csv.Parser.Record.All(string.IsNullOrWhiteSpace))
                continue;

            int universe;
            if (csv.TryGetField<int>("Universe", out var parsedUniverse))
            {
                universe = parsedUniverse;
                lastUniverse = universe;
            }
            else
                universe = lastUniverse;
             
            var channelRaw = csv.GetField("Channel");

            if (!int.TryParse(channelRaw, out var channel))
                continue;

            var fixtureNumRaw = csv.GetField("Fixture #");
            
            csv.TryGetField("Fixture", out string fixture);
            csv.TryGetField("Alignment", out int alignment);
            csv.TryGetField("Location", out string location);
            csv.TryGetField("Notes", out string notes);
            csv.TryGetField("Safe-to-patch", out string saveToPatch);
            
            entries.Add(new PatchEntry
            {
                Universe = universe,
                Channel = channel,
                Fixture = fixture ?? string.Empty,
                // empty = 0
                Alignment = alignment != null ? alignment : 0,
                
                Location = location ?? string.Empty,
                FixtureNumber = int.TryParse(fixtureNumRaw, out var fn) ? fn : null,
                
                Notes = notes ?? string.Empty,
                SafeToPatch = saveToPatch?? string.Empty,
            });
        }
        return entries;
    }
    
}