using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UninstallTools.Junk.Confidence;

namespace BCU_console
{
    internal sealed class UninstallOptions
    {
        public bool Quiet { get; private set; }
        public bool Unattended { get; private set; }
        public bool Verbose { get; private set; }
        public bool DryRun { get; private set; }
        public int Maximum { get; private set; } = int.MaxValue;
        public ConfidenceLevel? Cleanup { get; private set; }

        public static UninstallOptions Parse(IEnumerable<string> switches)
        {
            var options = new UninstallOptions();
            var hasMaximum = false;
            foreach (var argument in switches)
            {
                var parts = argument.Split('=', 2);
                switch (parts[0].ToUpperInvariant())
                {
                    case "/Q" when parts.Length == 1: options.Quiet = true; break;
                    case "/U" when parts.Length == 1: options.Unattended = true; break;
                    case "/V" when parts.Length == 1: options.Verbose = true; break;
                    case "/N" when parts.Length == 1:
                    case "--DRY-RUN" when parts.Length == 1:
                        options.DryRun = true;
                        break;
                    case "/J" when options.Cleanup == null:
                        var level = parts.Length == 1 ? nameof(ConfidenceLevel.VeryGood) : parts[1];
                        if (!Enum.GetNames<ConfidenceLevel>().Contains(level, StringComparer.OrdinalIgnoreCase))
                            throw new ArgumentException($"Invalid cleanup level '{level}'. Use a named confidence level.");
                        options.Cleanup = Enum.Parse<ConfidenceLevel>(level, true);
                        break;
                    case "--MAX" when !hasMaximum && parts.Length == 2:
                        if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var maximum) || maximum < 1)
                            throw new ArgumentException("--max requires a positive integer.");
                        options.Maximum = maximum;
                        hasMaximum = true;
                        break;
                    default:
                        throw new ArgumentException($"Unknown or repeated uninstall option '{argument}'. See BCU-console help.");
                }
            }
            return options;
        }
    }
}
