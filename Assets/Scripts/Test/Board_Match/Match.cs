namespace Test
{
    public sealed class Match
    {
        #region Fields

        public readonly int TypeId;
        public readonly int Score;
        public readonly TileData[] Tiles;

        #endregion

        #region Constructors

        public Match(TileData origin, TileData[] horizontal, TileData[] vertical)
        {
            TypeId = origin.TypeId;

            if (horizontal.Length >= 2 && vertical.Length >= 2)
            {
                Tiles = new TileData[horizontal.Length + vertical.Length + 1];

                Tiles[0] = origin;
                horizontal.CopyTo(Tiles, 1);
                vertical.CopyTo(Tiles, horizontal.Length + 1);
            }
            else if (horizontal.Length >= 2)
            {
                Tiles = new TileData[horizontal.Length + 1];

                Tiles[0] = origin;
                horizontal.CopyTo(Tiles, 1);
            }
            else if (vertical.Length >= 2)
            {
                Tiles = new TileData[vertical.Length + 1];

                Tiles[0] = origin;
                vertical.CopyTo(Tiles, 1);
            }
            else
            {
                Tiles = null;
            }

            Score = Tiles != null ? Tiles.Length : -1;
        }

        #endregion
    }
}
