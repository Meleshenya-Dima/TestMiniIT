namespace Test
{
    public readonly struct TileData
    {
        #region Fields

        public readonly int X;
        public readonly int Y;
        public readonly int TypeId;

        #endregion

        #region Constructors

        public TileData(int x, int y, int typeId)
        {
            X = x;
            Y = y;
            TypeId = typeId;
        }

        #endregion
    }
}
