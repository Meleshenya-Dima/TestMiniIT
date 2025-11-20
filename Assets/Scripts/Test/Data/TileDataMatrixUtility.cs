using System.Collections.Generic;


namespace Test
{
    public static class TileDataMatrixUtility
    {
        #region Public Methods

        public static void Swap(int x1, int y1, int x2, int y2, TileData[,] tiles)
        {
            TileData tile1 = tiles[x1, y1];

            tiles[x1, y1] = tiles[x2, y2];
            tiles[x2, y2] = tile1;
        }

        public static (TileData[], TileData[]) GetConnections(int originX, int originY, TileData[,] tiles)
        {
            TileData origin = tiles[originX, originY];

            int width = tiles.GetLength(0);
            int height = tiles.GetLength(1);

            List<TileData> horizontalConnections = new List<TileData>();
            List<TileData> verticalConnections = new List<TileData>();

            for (int x = originX - 1; x >= 0; x--)
            {
                TileData other = tiles[x, originY];

                if (other.TypeId != origin.TypeId) break;

                horizontalConnections.Add(other);
            }

            for (int x = originX + 1; x < width; x++)
            {
                TileData other = tiles[x, originY];

                if (other.TypeId != origin.TypeId) break;

                horizontalConnections.Add(other);
            }

            for (int y = originY - 1; y >= 0; y--)
            {
                TileData other = tiles[originX, y];

                if (other.TypeId != origin.TypeId) break;

                verticalConnections.Add(other);
            }

            for (int y = originY + 1; y < height; y++)
            {
                TileData other = tiles[originX, y];

                if (other.TypeId != origin.TypeId) break;

                verticalConnections.Add(other);
            }

            return (horizontalConnections.ToArray(), verticalConnections.ToArray());
        }

        public static Match FindBestMatch(TileData[,] tiles)
        {
            Match bestMatch = null;

            int width = tiles.GetLength(0);
            int height = tiles.GetLength(1);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    TileData tile = tiles[x, y];

                    (TileData[] h, TileData[] v) = GetConnections(x, y, tiles);

                    Match match = new Match(tile, h, v);

                    if (match.Score < 0) continue;

                    if (bestMatch == null || match.Score > bestMatch.Score)
                    {
                        bestMatch = match;
                    }
                }
            }

            return bestMatch;
        }

        public static List<Match> FindAllMatches(TileData[,] tiles)
        {
            List<Match> matches = new List<Match>();

            int width = tiles.GetLength(0);
            int height = tiles.GetLength(1);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    TileData tile = tiles[x, y];

                    (TileData[] h, TileData[] v) = GetConnections(x, y, tiles);

                    Match match = new Match(tile, h, v);

                    if (match.Score > -1)
                    {
                        matches.Add(match);
                    }
                }
            }

            return matches;
        }

        public static Move FindMove(TileData[,] tiles)
        {
            TileData[,] tilesCopy = (TileData[,])tiles.Clone();

            int width = tilesCopy.GetLength(0);
            int height = tilesCopy.GetLength(1);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (byte d = 0; d <= 3; d++)
                    {
                        (int offsetX, int offsetY) = GetDirectionOffset(d);

                        int x2 = x + offsetX;
                        int y2 = y + offsetY;

                        if (x2 < 0 || x2 >= width || y2 < 0 || y2 >= height) continue;

                        Swap(x, y, x2, y2, tilesCopy);

                        if (FindBestMatch(tilesCopy) != null) return new Move(x, y, x2, y2);

                        Swap(x2, y2, x, y, tilesCopy);
                    }
                }
            }

            return null;
        }

        public static Move FindBestMove(TileData[,] tiles)
        {
            TileData[,] tilesCopy = (TileData[,])tiles.Clone();

            int width = tilesCopy.GetLength(0);
            int height = tilesCopy.GetLength(1);

            int bestScore = int.MinValue;

            Move bestMove = null;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (byte d = 0; d <= 3; d++)
                    {
                        (int offsetX, int offsetY) = GetDirectionOffset(d);

                        int x2 = x + offsetX;
                        int y2 = y + offsetY;

                        if (x2 < 0 || x2 >= width || y2 < 0 || y2 >= height) continue;

                        Swap(x, y, x2, y2, tilesCopy);

                        Match match = FindBestMatch(tilesCopy);

                        if (match != null && match.Score > bestScore)
                        {
                            bestMove = new Move(x, y, x2, y2);

                            bestScore = match.Score;
                        }

                        Swap(x, y, x2, y2, tilesCopy);
                    }
                }
            }

            return bestMove;
        }

        #endregion

        #region Private Methods

        private static (int, int) GetDirectionOffset(byte direction)
        {
            switch (direction)
            {
                case 0: return (-1, 0);
                case 1: return (0, -1);
                case 2: return (1, 0);
                case 3: return (0, 1);
                default: return (0, 0);
            }
        }

        #endregion
    }
}
