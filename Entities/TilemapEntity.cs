using MonogameLibrary.Tilemaps;

namespace MonogameLibrary.Entities
{
    /// <summary>
    /// An entity that remains snapped to a tile map
    /// </summary>
    public abstract class TilemapEntity : Entity
    {
        #region Properties

        public Point Index;
        public Tilemap ParentMap { get; private set; }
        public new Vector2 Position => ParentMap.IndexToWorldPos(Index.X, Index.Y);

        #endregion Properties





        #region Init

        public TilemapEntity(string tag, Tilemap map, Point index) : base(tag)
        {
            ParentMap = map;
            Index = index;
        }

        #endregion Init






        #region Draw
        public virtual void Draw(SpriteBatch spriteBatch, Point index)
        {
        }

        #endregion Draw






        #region Util

        public Point GetNeighbourIndex(int x, int y)
        {
            return new Point(Index.X + x, Index.Y + y);
        }


        //public Tile GetNeighbourTile(int x, int y)
        //{
        //    Point index = GetNeighbourIndex(Index.X, Index.Y);
        //    return ParentMap.GetTile(index, "defaultLayer");
        //}


        /// <summary>
        /// Gets the 8 tiles immediately adjacent to the tile at given index
        /// </summary>
        /// <param name="index">Index of the tile whose neighbours we want</param>
        /// <returns>A list of the tile indexes of all neighbouring tiles</returns>
        public List<Point> GetAllNeighbours(Point index)
        {
            List<Point> neighbours = new List<Point>();

            for (int x = index.X - 1; x <= index.X + 1; x++)
            {
                for (int y = index.Y - 1; x <= index.Y + 1; y++)
                {
                    if (x != 0 && y != 0)
                    {
                        neighbours.Add(new Point(x, y));
                    }
                }
            }
            return neighbours;
        }


        public List<Point> GetCardinalNeighbours(Point index)
        {
            return
            [
              new Point(index.X, index.Y - 1), // Up
              new Point(index.X + 1, index.Y), // Right
              new Point(index.X, index.Y + 1), // Down
              new Point(index.X - 1, index.Y), // Left
            ];
        }

        #endregion Util

    }
}
