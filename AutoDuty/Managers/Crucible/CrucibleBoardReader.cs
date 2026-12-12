using ECommons;

namespace AutoDuty.Managers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Numerics;
    using Lumina.Excel;
    using Lumina.Excel.Sheets;

    public static class CrucibleBoardReader
    {
        private const int GridSpotEntry = 1;

        private const float MapCentre = 1024f;

        // TODO(api13): Crucible (game 7.5 content) -- the XBMContent / XBMContentStageEvent / XBMContentStageEventMap
        // sheets this reader walks are absent from the api13 Lumina.Excel shipped with TC 7.20; reader body removed.
        public static CrucibleBoard? Read(uint duty) => null;

        private readonly record struct GridSpot(int X, int Y);

        private readonly record struct Marker(Vector2 Position, uint Icon);
    }
}
