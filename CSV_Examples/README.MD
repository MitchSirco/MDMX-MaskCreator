# CSV Files Anatomy
MDMX-MaskCreator requires the usage of two .CSV files.
1. Fixtures. It showcases how a fixture works (like the channel count of a fixture)
2. Patch. It showcases where a fixture is located within the patch (Universe, Channel, etc.).

The following Header names are considered Case-Sensitive. If you get one wrong, the fixture or patch won't load.

The Order of the header columns is optional. So feel free to position your Columns how you want. (tho i still recommend using the same column order)

## Fixture library

The minimum required spec for a Fixture library looks like this:

```csv
Status,Channel Name,Channel
HEAD,Gobo Spot,13ch
HEAD,Cob Blinder,3ch
```

The `Status` lets MDMX-MaskCreator know if a row is a "Header" definition.

The `Channel Name` is the name of the Fixture itself.

The `Channel` is the count of how many channels that Fixture needs.


### Optional Data

A Fixture library can also contain the definition of each fixture channel and what it does.

However it requires more data and isn't used within the program, so you can skip this.

For Documentation sake, here is how that would look:
```csv
Status,Special,Channel Name,Channel,Type,Notes
HEAD,,Gobo Spot,13ch,Channel Type,A standard VRSL-like spotlight with 540 degree movement.
,540 Degrees,Pan,1,,NOTE:
,,Pan Fine,2,Linear,"Some fixture profiles made for VRSL have issues with Strobe and Gobo spin. Make sure ""open"" or ""still"" are set to the values below."
,540 Degrees,Tilt,3,Linear,
,,Tilt Fine,4,Linear,
,,Zoom,5,Linear,
,,Dimmer,6,Linear,
,,Strobe,7,Linear,0% [0] None," 1-50%[1-127] Slow>Fast"," 50-100%[128-255] Random Slow>Fast"
,,Red,8,Linear,
,,Green,9,Linear,
,,Blue,10,Linear,
,,GOBO Spin Speed,11,Linear,0% [0] None," 1-50%[1-127] Fast>Slow"," 50% Still"," 51-100%[128-255] Reverse Slow>Fast"
,,GOBO,12,Linear,16 selections," evenly spaced. [16 values apart] 0% being open"," 100% being video gobo."
,,Mover Speed,13,Linear,0% Slow > 100% Fast
,,,,,
HEAD,,Cob Blinder,3ch,Channel Type,A two cob blinder used on the DJ truss.
,,Dimmer 1,1,Linear,
,,Dimmer 2,2,Linear,
,,Strobe,3,Linear,0% [0] None," 1-50%[1-127] Slow>Fast"," 50-100%[128-255] Random Slow>Fast"
,,,,,
```

The `Special` lets us define anything special about a fixture channel.

The `Type` lets us define what kind of Type that fixture channel is. (Such as if its Linear, Selector, Positioner, etc.)

The `Notes` lets us define additional notes for a fixture channel



## Patch
The minimum required spec for the patch looks like this:
```csv
Universe,Channel,Fixture #,Alignment,Fixture,Location
1,1,,0,Patch Version,Global
1,2,,1,Misc,
1,3,,2,Misc,
1,4,,3,Misc,Force
1,5,,4,Misc,Truss Speed Override
1,6,,5,Misc,Truss Position
1,7,1,0,Mobile Truss,Truss 1
1,21,2,2,Mobile Truss,Truss 2
1,35,3,4,Mobile Truss,Truss 3
1,49,4,0,Mobile Truss,Truss 4
1,63,5,2,Mobile Truss,Truss 5
1,77,6,4,Mobile Truss,Truss 6
1,91,7,0,Mobile Truss,Truss 7
1,105,8,2,Mobile Truss,Truss 8
1,119,9,4,Mobile Truss,Truss 9
1,133,10,0,Mobile Truss,Truss 10
1,147,11,2,Mobile Truss,Truss 11
1,161,12,4,Mobile Truss,Truss 12
1,175,1,0,Gobo Spot,Truss 1
1,188,1,1,Gobo Spot,Truss 1
1,201,1,2,Gobo Spot,Truss 1
1,214,1,3,Gobo Spot,Truss 1
1,227,2,4,Gobo Spot,Truss 2
```
The `Universe` is the Universe this fixture lives in.

The `Channel` is the Channel this fixture lives in.

The `Fixture #` is an optional way to differenciate between equal Fixutres.

The `Alignment` is an optional slot offset within the starting column (0–5), used when fixtures are packed mid-column (see anatomy on how MDMX works).

The `Fixture` is the name of the Fixture, this fixture uses. This needs to match (case-sensitive) with a Fixture that's defined in the Fixture Library CSV.

The `Location` is a string for defining, where the Fixture lives within a World. Can also be used as addtional notes for the fixture.

While `Alignment` and `Fixture #` are optional, if your patch has them, definitely include them!

It is important, that a `Fixture` string matches with a `Fixture` name from the Fixture library (Case-Sensitive). Otherwise it wont show up.