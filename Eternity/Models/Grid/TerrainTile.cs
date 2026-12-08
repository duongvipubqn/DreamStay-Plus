namespace DreamStay.Eternity.Models.Grid
{
    public enum TerrainType
    {
        FloorStone,
        FloorGrass,
        CoverLow,
        WallHigh,
        Void,
        Brush,
        SpikeTrap,
        NexusA,
        NexusB,
        TowerA,
        TowerB
    }

    public class TerrainTile
    {
        public HexCoordinates Coordinates { get; set; }
        public TerrainType Type { get; set; }
        public bool IsPassable { get; set; }
        public bool BlocksVision { get; set; }
        public bool BlocksProjectile { get; set; }
        public bool LeapPassable { get; set; }

        public static TerrainTile Create(HexCoordinates coords, TerrainType type)
        {
            var tile = new TerrainTile
            {
                Coordinates = coords,
                Type = type
            };

            switch (type)
            {
                case TerrainType.FloorStone:
                case TerrainType.FloorGrass:
                    tile.IsPassable = true;
                    tile.BlocksVision = false;
                    tile.BlocksProjectile = false;
                    tile.LeapPassable = true;
                    break;

                case TerrainType.CoverLow:
                    tile.IsPassable = false;
                    tile.BlocksVision = false;
                    tile.BlocksProjectile = false;
                    tile.LeapPassable = true;
                    break;

                case TerrainType.WallHigh:
                case TerrainType.NexusA:
                case TerrainType.NexusB:
                case TerrainType.TowerA:
                case TerrainType.TowerB:
                    tile.IsPassable = false;
                    tile.BlocksVision = true;
                    tile.BlocksProjectile = true;
                    tile.LeapPassable = false;
                    break;

                case TerrainType.Void:
                    tile.IsPassable = false;
                    tile.BlocksVision = false;
                    tile.BlocksProjectile = false;
                    tile.LeapPassable = true;
                    break;

                case TerrainType.Brush:
                case TerrainType.SpikeTrap:
                    tile.IsPassable = true;
                    tile.BlocksVision = false;
                    tile.BlocksProjectile = false;
                    tile.LeapPassable = true;
                    break;
            }

            return tile;
        }
    }
}
