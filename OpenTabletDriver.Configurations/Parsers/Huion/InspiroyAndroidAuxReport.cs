using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Tablet.Wheel;

namespace OpenTabletDriver.Configurations.Parsers.UCLogic
{
    public struct InspiroyAndroidAuxReport : IAuxReport, IRelativeWheelReport
    {
        public InspiroyAndroidAuxReport(byte[] report)
        {
            Raw = report;

            AuxButtons =
            [
                // top four buttons above the wheel
                report[4].IsBitSet(3),
                report[4].IsBitSet(4),
                report[4].IsBitSet(5),
                report[4].IsBitSet(6),

                // bottom four buttons below the wheel
                report[4].IsBitSet(7),
                report[5].IsBitSet(0),
                report[5].IsBitSet(1),
                report[5].IsBitSet(2),

                // group buttons
                report[4].IsBitSet(0),
                report[4].IsBitSet(1),
                report[4].IsBitSet(2),
            ];

            AnalogDeltas = [(sbyte)report[6]];
        }

        public bool[] AuxButtons { set; get; }
        public int[] AnalogDeltas { get; set; }
        public byte[] Raw { set; get; }
    }
}
