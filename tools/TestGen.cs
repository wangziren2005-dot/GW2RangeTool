using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace GW2RangeTool
{
    public static class TestGen
    {
        public static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("usage: TestGen.exe <frostyDir> <outDir> [hitboxFactor] [aimingRange]");
                return 1;
            }
            try
            {
                string frosty = args[0];
                string outDir = args[1];
                Bootstrap.Install(frosty);
                GenerationOptions o = new GenerationOptions();
                o.FrostyDirectory = frosty;
                o.OutputDirectory = outDir;
                o.GenerateZombie = true;
                o.GeneratePlant = true;
                o.GenerateAimAssist = true;
                if (args.Length >= 3)
                {
                    double factor = double.Parse(args[2], CultureInfo.InvariantCulture);
                    o.ZombieFactor = factor;
                    o.PlantFactor = factor;
                }
                if (args.Length >= 4)
                {
                    o.AimingRange = double.Parse(args[3], CultureInfo.InvariantCulture);
                }
                if (args.Length >= 5 && string.Equals(args[4], "length", StringComparison.OrdinalIgnoreCase))
                {
                    o.ModifyCapsuleLength = true;
                }
                if (args.Length >= 6 && string.Equals(args[5], "nosticky", StringComparison.OrdinalIgnoreCase))
                {
                    o.EnhancedStickyBox = false;
                }
                List<string> files = ModGenerator.Generate(o);
                foreach (string f in files)
                    Console.WriteLine("OK " + f);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR " + ex.GetType().FullName + ": " + ex.Message);
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    Console.WriteLine("INNER " + inner.GetType().FullName + ": " + inner.Message);
                    inner = inner.InnerException;
                }
                return 2;
            }
        }
    }
}
