# Building Project66Rules.dll

One file, `Project66Rules.cs`, compiled as a C# library.

References from `Nuclear Option/NuclearOption_Data/Managed`: `mscorlib`, `netstandard`, `System`, `System.Core`, `Assembly-CSharp`, `UnityEngine` and its modules, `UnityEngine.UI`, `Unity.TextMeshPro`, `Mirage`.

References from `BepInEx/core`: `BepInEx`, `0Harmony`.

What it does, only on this aircraft:

1. swings the sting gun out and in
2. keeps the balance of the hull where the flight model wants it
3. offers the stores of Kuznia Arsenal, if that pack is installed
4. switches the gun between 57 and 76 mm
5. turns the ball under the chin and tells the laser about incoming missiles
6. shows her own front view on the weapon screen
