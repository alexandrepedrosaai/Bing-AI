namespace Zenith.Core.Telemetry;public static class Redaction {public static string Mask(string? value)=>string.IsNullOrEmpty(value)?string.Empty:new string('*',Math.Min(value.Length,12));}
