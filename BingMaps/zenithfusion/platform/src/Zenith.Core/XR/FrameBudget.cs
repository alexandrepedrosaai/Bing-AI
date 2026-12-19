namespace Zenith.Core.XR;public static class FrameBudget {public static double Milliseconds(double hz)=>hz>0?1000/hz:throw new ArgumentOutOfRangeException(nameof(hz));}
