using System;
using System.Collections.Generic;
using UnityEngine;

namespace LudoGrade.Rogueliter.Lab
{
    /// <summary>
    /// Plain Minesweeper: one board, reveal and flag, win or lose. No score, no runs, no modifiers. It is the "before" for
    /// Rogueliter: the basic game the skill turns into a roguelite. Everything is built from code at Start, so the scene only
    /// needs an orthographic main camera and this component.
    ///
    /// The events are the hooks a roguelite layer attaches to (a reveal is the natural scoring event); the game itself
    /// never listens to them.
    /// </summary>
    public sealed class PlainMinesweeper : MonoBehaviour
    {
        private static readonly Color HiddenColor = new(0.32f, 0.34f, 0.4f);
        private static readonly Color OpenColor = new(0.82f, 0.82f, 0.8f);
        private static readonly Color MineColor = new(0.85f, 0.25f, 0.2f);
        private static readonly Color[] NumberColors =
        {
            Color.clear,
            new(0.1f, 0.3f, 0.9f),
            new(0.1f, 0.55f, 0.2f),
            new(0.85f, 0.15f, 0.15f),
            new(0.2f, 0.1f, 0.6f),
            new(0.55f, 0.1f, 0.1f),
            new(0.1f, 0.5f, 0.55f),
            Color.black,
            new(0.4f, 0.4f, 0.4f),
        };

        [SerializeField] private int _width = 9;
        [SerializeField] private int _height = 9;
        [SerializeField] private int _mines = 10;
        [Tooltip("0 picks a new seed for every board.")]
        [SerializeField] private int _seed = 0;

        private Camera _camera;
        private Sprite _square;
        private Font _font;
        private SpriteRenderer[] _cells = Array.Empty<SpriteRenderer>();
        private TextMesh[] _labels = Array.Empty<TextMesh>();
        private TextMesh _hud;
        private Transform _grid;
        private float _startTime;
        private float _endTime;

        public event Action BoardStarted;
        public event Action<IReadOnlyList<(int x, int y)>> CellsRevealed;
        public event Action<int, int, bool> FlagToggled;
        public event Action<int, int> MineHit;
        public event Action Won;

        public MinesweeperBoard Board { get; private set; }
        public ulong CurrentSeed { get; private set; }

        private void Start()
        {
            _camera = Camera.main;
            if (_camera == null || !_camera.orthographic)
            {
                Debug.LogWarning("[Rogueliter Lab] PlainMinesweeper needs an orthographic camera tagged MainCamera.");
                enabled = false;
                return;
            }

            _square = MakeSquareSprite();
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _hud = MakeLabel(transform, 0.07f, TextAnchor.UpperCenter, Color.white);
            NewBoard();
        }

        private void Update()
        {
            if (LabInput.RestartPressed())
            {
                NewBoard();
                return;
            }

            UpdateHud();

            bool reveal = LabInput.PrimaryPressed();
            bool flag = LabInput.SecondaryPressed();
            if ((!reveal && !flag) || !LabInput.TryPointer(out Vector2 pointer) || !TryCellAt(pointer, out int x, out int y))
                return;

            if (flag)
            {
                bool before = Board.IsFlagged(x, y);
                bool flagged = Board.ToggleFlag(x, y);
                if (flagged != before)
                {
                    Paint(x, y);
                    FlagToggled?.Invoke(x, y, flagged);
                }

                return;
            }

            List<(int x, int y)> opened = Board.Reveal(x, y);
            if (opened.Count == 0)
                return;

            foreach ((int cx, int cy) in opened)
                Paint(cx, cy);

            CellsRevealed?.Invoke(opened);

            if (Board.State == BoardState.Lost)
            {
                _endTime = Time.time;
                ShowAllMines();
                MineHit?.Invoke(x, y);
            }
            else if (Board.State == BoardState.Won)
            {
                _endTime = Time.time;
                Won?.Invoke();
            }
        }

        /// <summary>Starts a fresh board. Pass a seed to replay a board; 0 uses the inspector seed or a new random one.</summary>
        public void NewBoard(ulong seed = 0)
        {
            CurrentSeed = seed != 0 ? seed : _seed != 0 ? (ulong)(uint)_seed : (ulong)DateTime.UtcNow.Ticks;
            Board = new MinesweeperBoard(_width, _height, _mines, CurrentSeed);
            BuildGrid();
            _startTime = Time.time;
            _endTime = -1f;
            BoardStarted?.Invoke();
        }

        private void BuildGrid()
        {
            if (_grid != null)
                Destroy(_grid.gameObject);

            _grid = new GameObject("Grid").transform;
            _grid.SetParent(transform, false);
            _cells = new SpriteRenderer[_width * _height];
            _labels = new TextMesh[_width * _height];

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    GameObject cell = new($"Cell {x},{y}");
                    cell.transform.SetParent(_grid, false);
                    cell.transform.localPosition = CellCentre(x, y);
                    cell.transform.localScale = new Vector3(0.92f, 0.92f, 1f);

                    SpriteRenderer spriteRenderer = cell.AddComponent<SpriteRenderer>();
                    spriteRenderer.sprite = _square;
                    _cells[y * _width + x] = spriteRenderer;

                    TextMesh label = MakeLabel(cell.transform, 0.1f, TextAnchor.MiddleCenter, Color.black);
                    label.transform.localScale = new Vector3(1f / 0.92f, 1f / 0.92f, 1f);
                    _labels[y * _width + x] = label;
                    Paint(x, y);
                }
            }

            _camera.orthographicSize = Mathf.Max(_height * 0.5f + 1.2f, (_width * 0.5f + 0.6f) / _camera.aspect);
            _hud.transform.localPosition = new Vector3(0f, _height * 0.5f + 1f, 0f);
        }

        private void Paint(int x, int y)
        {
            int index = y * _width + x;
            SpriteRenderer cell = _cells[index];
            TextMesh label = _labels[index];

            if (!Board.IsRevealed(x, y))
            {
                cell.color = HiddenColor;
                label.text = Board.IsFlagged(x, y) ? "F" : string.Empty;
                label.color = Color.white;
                return;
            }

            if (Board.IsMine(x, y))
            {
                cell.color = MineColor;
                label.text = "*";
                label.color = Color.black;
                return;
            }

            int adjacent = Board.AdjacentMines(x, y);
            cell.color = OpenColor;
            label.text = adjacent > 0 ? adjacent.ToString() : string.Empty;
            label.color = NumberColors[adjacent];
        }

        private void ShowAllMines()
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (!Board.IsMine(x, y) || Board.IsRevealed(x, y))
                        continue;

                    _labels[y * _width + x].text = "*";
                    _labels[y * _width + x].color = Color.white;
                }
            }
        }

        private void UpdateHud()
        {
            float elapsed = (_endTime >= 0f ? _endTime : Time.time) - _startTime;
            string status = Board.State switch
            {
                BoardState.Won => "  Cleared! R for a new board",
                BoardState.Lost => "  Boom. R for a new board",
                _ => string.Empty,
            };

            _hud.text = $"Mines {Board.MineCount - Board.FlagCount}   Time {Mathf.FloorToInt(elapsed)}{status}";
        }

        private bool TryCellAt(Vector2 screen, out int x, out int y)
        {
            Vector3 world = _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));
            Vector3 local = _grid.InverseTransformPoint(world);
            x = Mathf.FloorToInt(local.x + _width * 0.5f);
            y = Mathf.FloorToInt(local.y + _height * 0.5f);
            return Board.InBounds(x, y);
        }

        private Vector3 CellCentre(int x, int y) => new(x - (_width - 1) * 0.5f, y - (_height - 1) * 0.5f, 0f);

        private TextMesh MakeLabel(Transform parent, float characterSize, TextAnchor anchor, Color color)
        {
            GameObject labelObject = new("Label");
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = new Vector3(0f, 0f, -0.01f);

            TextMesh text = labelObject.AddComponent<TextMesh>();
            text.font = _font;
            text.fontSize = 48;
            text.characterSize = characterSize;
            text.anchor = anchor;
            text.alignment = TextAlignment.Center;
            text.color = color;
            MeshRenderer meshRenderer = labelObject.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = _font.material;
            meshRenderer.sortingOrder = 1;
            return text;
        }

        private static Sprite MakeSquareSprite()
        {
            Texture2D texture = new(4, 4) { filterMode = FilterMode.Point, name = "PlainMinesweeperSquare" };
            Color[] pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.white;

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
        }
    }
}
