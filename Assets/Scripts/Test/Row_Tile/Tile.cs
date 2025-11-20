using UnityEngine;
using UnityEngine.UI;

namespace Test
{
    public sealed class Tile : MonoBehaviour, ITile
    {
        [HideInInspector] public int x = 0;
        [HideInInspector] public int y = 0;

        [Header("References")]
        [SerializeField] private Image icon = null;
        [SerializeField] private Button button = null;
        [SerializeField] private TileType _type = null;

        public int X => x;
        public int Y => y;

        public TileData Data => new TileData(x, y, _type != null ? _type.Id : -1);
        public bool IsEmpty => _type == null;

        public TileType Type
        {
            get => _type;
            set
            {
                _type = value;
                if (icon != null)
                {
                    icon.sprite = _type != null ? _type.Sprite : null;
                }
            }
        }

        public Image Icon
        {
            get => icon;
            set => icon = value;
        }

        public Button Button => button;

        public void SetPosition(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
