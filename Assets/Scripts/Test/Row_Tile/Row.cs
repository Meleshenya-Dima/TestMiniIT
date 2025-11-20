using UnityEngine;

namespace Test
{
    public sealed class Row : MonoBehaviour
    {
        #region Fields

        [SerializeField]
        private Tile[] tiles = null;

        #endregion

        #region Properties

        public Tile[] Tiles
        {
            get => tiles;
            set => tiles = value;
        }

        #endregion
    }
}
