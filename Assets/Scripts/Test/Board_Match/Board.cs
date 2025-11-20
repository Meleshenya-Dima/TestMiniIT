using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using Test;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Test
{
    public sealed class Board : MonoBehaviour
    {
        #region Fields

        [SerializeField]
        private TileType[] tileTypes = null;

        [SerializeField]
        private Row[] rows = null;

        [SerializeField]
        private AudioClip matchSound = null;

        [SerializeField]
        private AudioSource audioSource = null;

        [SerializeField]
        private float tweenDuration = 0.5f;

        [SerializeField]
        private Transform swappingOverlay = null;

        private readonly List<Tile> _selection = new List<Tile>();

        private bool _isSwapping = false;
        private bool _isMatching = false;
        private bool _isShuffling = false;

        #endregion

        #region Events

        public event Action<TileType, int> OnMatch;

        #endregion

        #region Properties

        private TileData[,] Matrix
        {
            get
            {
                int width = rows[0].Tiles.Length;
                int height = rows.Length;

                TileData[,] data = new TileData[width, height];

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        data[x, y] = GetTile(x, y).Data;
                    }
                }

                return data;
            }
        }

        #endregion

        #region Unity Methods

        private void Start()
        {
            int width = rows[0].Tiles.Length;
            int height = rows.Length;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Tile tile = GetTile(x, y);

                    tile.x = x;
                    tile.y = y;

                    tile.Type = tileTypes[Random.Range(0, tileTypes.Length)];

                    tile.Button.onClick.AddListener(() => Select(tile));
                }
            }

            OnMatch += (type, count) => Debug.Log($"Matched {count}x {type.name}.");
        }

        #endregion

        #region Private Methods

        private Tile GetTile(int x, int y)
        {
            return rows[y].Tiles[x];
        }

        private Tile[] GetTiles(TileData[] tileData)
        {
            int length = tileData.Length;

            Tile[] tiles = new Tile[length];

            for (int i = 0; i < length; i++)
            {
                tiles[i] = GetTile(tileData[i].X, tileData[i].Y);
            }

            return tiles;
        }

        private async void Select(Tile tile)
        {
            if (_isSwapping || _isMatching || _isShuffling) return;

            if (!_selection.Contains(tile))
            {
                if (_selection.Count > 0)
                {
                    if ((Math.Abs(tile.x - _selection[0].x) == 1 && tile.y == _selection[0].y) ||
                        (Math.Abs(tile.y - _selection[0].y) == 1 && tile.x == _selection[0].x))
                    {
                        _selection.Add(tile);
                    }
                }
                else
                {
                    _selection.Add(tile);
                }
            }

            if (_selection.Count < 2) return;

            await SwapAsync(_selection[0], _selection[1]);

            if (!await TryMatchAsync())
            {
                await SwapAsync(_selection[0], _selection[1]);
            }

            _selection.Clear();
        }

        private async Task SwapAsync(Tile tile1, Tile tile2)
        {
            _isSwapping = true;

            Image icon1 = tile1.Icon;
            Image icon2 = tile2.Icon;

            Transform t1 = icon1.transform;
            Transform t2 = icon2.transform;

            t1.SetParent(swappingOverlay);
            t2.SetParent(swappingOverlay);

            t1.SetAsLastSibling();
            t2.SetAsLastSibling();

            Sequence seq = DOTween.Sequence();

            seq.Join(t1.DOMove(t2.position, tweenDuration).SetEase(Ease.OutBack))
               .Join(t2.DOMove(t1.position, tweenDuration).SetEase(Ease.OutBack));

            await seq.Play().AsyncWaitForCompletion();

            t1.SetParent(tile2.transform);
            t2.SetParent(tile1.transform);

            tile1.Icon = icon2;
            tile2.Icon = icon1;

            TileType tmp = tile1.Type;
            tile1.Type = tile2.Type;
            tile2.Type = tmp;

            _isSwapping = false;
        }

        private async Task<bool> TryMatchAsync()
        {
            _isMatching = true;

            bool didMatch = false;

            Match match = TileDataMatrixUtility.FindBestMatch(Matrix);

            while (match != null)
            {
                didMatch = true;

                Tile[] tiles = GetTiles(match.Tiles);

                Sequence deflate = DOTween.Sequence();

                foreach (Tile t in tiles)
                {
                    deflate.Join(t.Icon.transform.DOScale(Vector3.zero, tweenDuration).SetEase(Ease.InBack));
                }

                audioSource.PlayOneShot(matchSound);

                await deflate.Play().AsyncWaitForCompletion();

                foreach (Tile t in tiles)
                {
                    t.Type = null;
                }

                Collapse();

                await Refill();

                OnMatch?.Invoke(tileTypes.First(tt => tt.Id == match.TypeId), tiles.Length);

                match = TileDataMatrixUtility.FindBestMatch(Matrix);
            }

            _isMatching = false;
            return didMatch;
        }

        private void Collapse()
        {
            int width = rows[0].Tiles.Length;
            int height = rows.Length;

            Sequence seq = DOTween.Sequence();

            for (int x = 0; x < width; x++)
            {
                int writeY = height - 1;

                for (int y = height - 1; y >= 0; y--)
                {
                    Tile tile = rows[y].Tiles[x];

                    if (tile.Type != null)
                    {
                        if (writeY != y)
                        {
                            Tile targetTile = rows[writeY].Tiles[x];

                            targetTile.Type = tile.Type;

                            tile.Icon.transform.SetParent(targetTile.transform, true);
                            seq.Join(tile.Icon.transform.DOMove(targetTile.transform.position, tweenDuration).SetEase(Ease.OutBack));

                            Image tempIcon = targetTile.Icon;
                            targetTile.Icon = tile.Icon;
                            tile.Icon = tempIcon;

                            tile.Type = null;
                        }

                        writeY--;
                    }
                }
            }

            seq.Play();
        }

        private async Task Refill()
        {
            int width = rows[0].Tiles.Length;
            int height = rows.Length;

            Sequence seq = DOTween.Sequence();

            for (int x = 0; x < width; x++)
            {
                for (int y = height - 1; y >= 0; y--)
                {
                    Tile tile = rows[y].Tiles[x];

                    if (tile.Type == null)
                    {
                        tile.Type = tileTypes[Random.Range(0, tileTypes.Length)];

                        tile.Icon.transform.SetParent(tile.transform, true);

                        Vector3 startPos = tile.transform.position + Vector3.up * height * tile.Icon.rectTransform.rect.height;
                        tile.Icon.transform.position = startPos;
                        tile.Icon.transform.localScale = Vector3.zero;
                        tile.Icon.SetAllDirty();

                        seq.Join(tile.Icon.transform.DOMove(tile.transform.position, tweenDuration).SetEase(Ease.OutBack));
                        seq.Join(tile.Icon.transform.DOScale(Vector3.one, tweenDuration).SetEase(Ease.OutBack));
                    }
                }
            }

            await seq.Play().AsyncWaitForCompletion();
        }

        #endregion
    }
}
