using UnityEngine;

namespace Test
{
    [CreateAssetMenu(menuName = "Match/Tile")]
    public sealed class TileType : ScriptableObject
    {
        #region Fields

        [SerializeField]
        private int id = 0;

        [SerializeField]
        private int value = 0;

        [SerializeField]
        private Sprite sprite = null;

        #endregion

        #region Properties

        public int Id
        {
            get => id;
            set => id = value;
        }

        public int Value
        {
            get => this.value;
            set => this.value = value;
        }

        public Sprite Sprite
        {
            get => sprite;
            set => sprite = value;
        }

        #endregion
    }
}
