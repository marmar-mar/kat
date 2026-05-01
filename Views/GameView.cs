using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CatMergeRowPaw.Controllers;

namespace CatMergeRowPaw.Views
{
    public class GameView
    {
        private readonly SpriteBatch _spriteBatch;
        private readonly Texture2D _pixel;
        private readonly TextRenderer _textRenderer;
        private readonly Texture2D _menuBackgroundTexture;
        private readonly Texture2D _matchBackgroundTexture;
        private readonly Texture2D _mergeBackgroundTexture;
        private readonly Texture2D[] _pawTextures;
        private readonly Texture2D[] _catTextures;
        private readonly Texture2D _floorTexture;
        private readonly Texture2D _sandTexture;

        private static readonly Color GameTextPink = new Color(255, 182, 193);
        private static readonly Color GameBorderColor = new Color(0, 0, 0, 128);

        public Rectangle MatchBoardRect { get; } = new Rectangle(240, 90, 480, 430);
        public Rectangle MergeBoardRect { get; } = new Rectangle(280, 80, 400, 400);
        public Rectangle InventoryPanelRect { get; } = new Rectangle(700, 140, 120, 120);
        public Rectangle MenuCatRect { get; } = new Rectangle(360, 80, 240, 240);
        public Rectangle MatchButtonRect { get; } = new Rectangle(320, 240, 320, 70);
        public Rectangle MergeButtonRect { get; } = new Rectangle(320, 330, 320, 70);
        public Rectangle ExitButtonRect { get; } = new Rectangle(320, 420, 320, 70);
        public Rectangle BackButtonRect { get; } = new Rectangle(20, 20, 160, 50);
        public Rectangle LevelCompleteRect { get; } = new Rectangle(220, 200, 520, 180);
        public Rectangle LevelCompletePanelRect { get; } = new Rectangle(320, 120, 320, 320);
        public Rectangle LevelNextRect { get; } = new Rectangle(360, 220, 240, 60);
        public Rectangle LevelMenuRect { get; } = new Rectangle(360, 290, 240, 60);
        public Rectangle LevelExitRect { get; } = new Rectangle(360, 360, 240, 60);
        public Rectangle PauseContinueRect { get; } = new Rectangle(380, 200, 200, 50);
        public Rectangle PauseMenuRect { get; } = new Rectangle(380, 270, 200, 50);
        public Rectangle PauseExitRect { get; } = new Rectangle(380, 340, 200, 50);
        public Rectangle SettingsStretchRect { get; } = new Rectangle(320, 300, 320, 70);

        public GameView(SpriteBatch spriteBatch, Texture2D pixel, TextRenderer textRenderer, Texture2D menuBackgroundTexture, Texture2D matchBackgroundTexture, Texture2D mergeBackgroundTexture, Texture2D[] pawTextures, Texture2D[] catTextures, Texture2D floorTexture, Texture2D sandTexture)
        {
            _spriteBatch = spriteBatch;
            _pixel = pixel;
            _textRenderer = textRenderer;
            _menuBackgroundTexture = menuBackgroundTexture;
            _matchBackgroundTexture = matchBackgroundTexture;
            _mergeBackgroundTexture = mergeBackgroundTexture;
            _pawTextures = pawTextures;
            _catTextures = catTextures;
            _floorTexture = floorTexture;
            _sandTexture = sandTexture;
        }

        public void Draw(GameMode mode, Match3Controller match3, Controllers.MergeController merge, Controllers.GameController controller, Point? selectedMatchCell, Point? selectedMergeCell, bool levelComplete, bool hasCatReward, bool isPaused)
        {
            if (mode == GameMode.Menu)
            {
                DrawMenu(hasCatReward);
            }
            else if (mode == GameMode.Match3)
            {
                DrawMatchBoard(match3, selectedMatchCell, levelComplete, match3.GetAnimatingTiles());
            }
            else if (mode == GameMode.Merge)
            {
                DrawMergeBoard(merge, selectedMergeCell, controller);
            }
            else if (mode == GameMode.Settings)
            {
                DrawSettings(controller);
            }

            if (isPaused)
            {
                DrawPauseMenu();
            }
        }


        private void DrawMergeBoard(Controllers.MergeController merge, Point? selectedCell, Controllers.GameController controller)
        {
            _spriteBatch.Draw(_mergeBackgroundTexture, new Rectangle(0, 0, 960, 560), Color.White);
            DrawRectangle(BackButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(BackButtonRect, GameBorderColor);
            DrawText("Меню", new Vector2(BackButtonRect.X + 14, BackButtonRect.Y + 12), GameTextPink);
            DrawCenteredTitleWithShadow("Песочное поле", 10, GameTextPink, new Color(0, 0, 0, 160));

            DrawRectangle(MergeBoardRect, new Color(0, 0, 0, 150));
            var board = merge.Board;
            var cellWidth = MergeBoardRect.Width / board.Width;
            var cellHeight = MergeBoardRect.Height / board.Height;

            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    var cellRect = new Rectangle(
                        MergeBoardRect.X + x * cellWidth,
                        MergeBoardRect.Y + y * cellHeight,
                        cellWidth - 4,
                        cellHeight - 4);

                    if (board.IsOpenCell[x, y])
                    {
                        DrawTexture(cellRect, _floorTexture);
                        if (board.Cats[x, y] != null)
                        {
                            DrawTexture(cellRect, GetCatTexture(board.Cats[x, y]!.Level));
                        }
                    }
                    else if (board.HasSandCover[x, y])
                    {
                        DrawTexture(cellRect, _sandTexture);
                    }
                    else
                    {
                        DrawTexture(cellRect, _floorTexture);
                        if (board.Cats[x, y] != null)
                        {
                            DrawTexture(cellRect, GetCatTexture(board.Cats[x, y]!.Level));
                        }
                        DrawRectangle(cellRect, new Color(0, 0, 0, 120));
                    }

                    if (selectedCell.HasValue && selectedCell.Value.X == x && selectedCell.Value.Y == y)
                    {
                        DrawBorder(cellRect, Color.Yellow);
                    }
                }
            }

            DrawInventoryPanel(controller);
        }

        private Texture2D GetPawTexture(TileType type)
        {
            return _pawTextures[(int)type % _pawTextures.Length];
        }

        private Texture2D GetCatTexture(int level)
        {
            var index = MathHelper.Clamp(level - 1, 0, _catTextures.Length - 1);
            return _catTextures[index];
        }

        private void DrawInventoryPanel(Controllers.GameController controller)
        {
            DrawRectangle(InventoryPanelRect, new Color(0, 0, 0, 128));
            DrawBorder(InventoryPanelRect, GameBorderColor);
            DrawCenteredText("Котики", new Rectangle(InventoryPanelRect.X, InventoryPanelRect.Y + 8, InventoryPanelRect.Width, 22), GameTextPink);

            var iconSize = 16;
            var iconSpacing = 20;
            var startX = InventoryPanelRect.X + 10;
            var startY = InventoryPanelRect.Y + 40;
            var drawCount = System.Math.Min(6, controller.CatInventory.Count);

            for (var i = 0; i < drawCount; i++)
            {
                var iconRect = new Rectangle(startX + (i % 3) * iconSpacing, startY + (i / 3) * iconSpacing, iconSize, iconSize);
                DrawRectangle(iconRect, controller.CatInventory[i].GetColor());
                DrawBorder(iconRect, GameBorderColor);
            }

            DrawCenteredText(controller.UnplacedCatCount.ToString(), new Rectangle(InventoryPanelRect.X, InventoryPanelRect.Y + 80, InventoryPanelRect.Width, InventoryPanelRect.Height - 80), GameTextPink);
        }

        private void DrawMenu(bool hasCatReward)
        {
            _spriteBatch.Draw(_menuBackgroundTexture, new Rectangle(0, 0, 960, 560), Color.White);
            DrawCenteredTitleWithShadow("Cat Merge Row Paw", 80, Color.Black, new Color(0, 0, 0, 140));

            DrawRectangle(MatchButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(MatchButtonRect, Color.White);
            DrawCenteredText("Три в ряд", MatchButtonRect, GameTextPink);

            DrawRectangle(MergeButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(MergeButtonRect, Color.White);
            DrawCenteredText("Песочное поле", MergeButtonRect, GameTextPink);

            DrawRectangle(ExitButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(ExitButtonRect, Color.White);
            DrawCenteredText("Выйти из игры", ExitButtonRect, GameTextPink);
        }

        private void DrawLevelCompletePanel()
        {
            DrawRectangle(new Rectangle(0, 0, 960, 560), new Color(0, 0, 0, 150));
            DrawRectangle(LevelCompletePanelRect, new Color(0, 0, 0, 180));
            DrawBorder(LevelCompletePanelRect, GameBorderColor);

            DrawCenteredText("Уровень пройден!", new Rectangle(LevelCompletePanelRect.X, LevelCompletePanelRect.Y + 20, LevelCompletePanelRect.Width, 30), GameTextPink);

            DrawRectangle(LevelNextRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelNextRect, GameBorderColor);
            DrawCenteredText("Следующий уровень", LevelNextRect, GameTextPink);

            DrawRectangle(LevelMenuRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelMenuRect, GameBorderColor);
            DrawCenteredText("Вернуться в меню", LevelMenuRect, GameTextPink);

            DrawRectangle(LevelExitRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelExitRect, GameBorderColor);
            DrawCenteredText("Выйти из игры", LevelExitRect, GameTextPink);
        }

        private void DrawSettings(Controllers.GameController controller)
        {
            DrawRectangle(new Rectangle(0, 0, 960, 560), new Color(40, 40, 80));
            DrawText("Настройки", new Vector2(400, 20), Color.Black);

            DrawRectangle(SettingsStretchRect, new Color(80, 80, 120, 180));
            DrawBorder(SettingsStretchRect, Color.White);
            DrawText("Растянуть на экран: " + (controller.StretchToFill ? "Вкл" : "Выкл"), new Vector2(SettingsStretchRect.X + 20, SettingsStretchRect.Y + 20), Color.Black);

            DrawRectangle(BackButtonRect, new Color(80, 80, 120, 180));
            DrawBorder(BackButtonRect, Color.White);
            DrawText("Назад", new Vector2(BackButtonRect.X + 14, BackButtonRect.Y + 12), Color.Black);
        }

        private void DrawMatchBoard(Match3Controller match3, Point? selectedCell, bool levelComplete, IEnumerable<Controllers.TileAnimation> animatingTiles)
        {
            _spriteBatch.Draw(_matchBackgroundTexture, new Rectangle(0, 0, 960, 560), Color.White);
            DrawRectangle(BackButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(BackButtonRect, GameBorderColor);
            DrawText("Меню", new Vector2(BackButtonRect.X + 14, BackButtonRect.Y + 12), GameTextPink);

            var infoPanelWidth = 560;
            var infoPanelHeight = 32;
            var infoPanelX = (960 - infoPanelWidth) / 2;
            var infoPanelY = 10;
            var levelPanel = new Rectangle(infoPanelX, infoPanelY, infoPanelWidth / 2 - 6, infoPanelHeight);
            var remainingPanel = new Rectangle(infoPanelX + infoPanelWidth / 2 + 6, infoPanelY, infoPanelWidth / 2 - 6, infoPanelHeight);
            var scoreRect = new Rectangle(infoPanelX, infoPanelY + infoPanelHeight + 10, infoPanelWidth, 24);

            DrawRectangle(levelPanel, new Color(0, 0, 0, 128));
            DrawBorder(levelPanel, GameBorderColor);
            DrawCenteredText($"Уровень {match3.CurrentLevel}", levelPanel, GameTextPink);

            DrawRectangle(remainingPanel, new Color(0, 0, 0, 128));
            DrawBorder(remainingPanel, GameBorderColor);
            DrawCenteredText($"Осталось {match3.MatchesRequired - match3.MatchesMade} комбинаций", remainingPanel, GameTextPink);

            DrawRectangle(scoreRect, new Color(0, 0, 0, 128));
            DrawBorder(scoreRect, GameBorderColor);
            DrawCenteredText($"Счет: {match3.Score}", scoreRect, GameTextPink);

            var board = match3.Board;
            DrawRectangle(MatchBoardRect, new Color(0, 0, 0, 150));
            var cellWidth = MatchBoardRect.Width / board.Width;
            var cellHeight = MatchBoardRect.Height / board.Height;

            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    var tile = board.Tiles[x, y];
                    var cellRect = new Rectangle(
                        MatchBoardRect.X + x * cellWidth,
                        MatchBoardRect.Y + y * cellHeight,
                        cellWidth - 2,
                        cellHeight - 2);

                    var yOffset = match3.GetTileYOffset(new Point(x, y));
                    cellRect.Y += (int)yOffset;

                    DrawRectangle(cellRect, new Color(25, 25, 35));

                    if (tile != null)
                    {
                        DrawTexture(cellRect, GetPawTexture(tile.Type));
                    }
                    else
                    {
                        DrawRectangle(cellRect, new Color(50, 50, 80));
                    }

                    if (selectedCell.HasValue && selectedCell.Value.X == x && selectedCell.Value.Y == y)
                    {
                        DrawBorder(cellRect, GameBorderColor);
                    }
                }
            }

            if (levelComplete && match3.CurrentLevel == 1)
            {
                DrawRectangle(LevelCompleteRect, new Color(0, 0, 0, 180));
                var inner = new Rectangle(LevelCompleteRect.X + 10, LevelCompleteRect.Y + 10, LevelCompleteRect.Width - 20, LevelCompleteRect.Height - 20);
                DrawRectangle(inner, new Color(0, 0, 0, 180));
                DrawBorder(inner, GameBorderColor);
                DrawCenteredText("Уровень пройден!", new Rectangle(inner.X, inner.Y + 20, inner.Width, 30), GameTextPink);
                DrawCenteredText("Вернитесь в меню и переходите в Песочное поле!", new Rectangle(inner.X + 10, inner.Y + 70, inner.Width - 20, 60), GameTextPink);
            }
            else if (levelComplete && match3.CurrentLevel > 1)
            {
                DrawLevelCompletePanel();
            }
        }

        private void DrawText(string text, Vector2 position, Color color)
        {
            var texture = _textRenderer.GetTextTexture(text, color);
            _spriteBatch.Draw(texture, position, Color.White);
        }

        private void DrawCenteredText(string text, Rectangle rect, Color color)
        {
            var texture = _textRenderer.GetTextTexture(text, color);
            var position = new Vector2(rect.X + (rect.Width - texture.Width) / 2, rect.Y + (rect.Height - texture.Height) / 2);
            _spriteBatch.Draw(texture, position, Color.White);
        }

        private void DrawCenteredTitle(string text, int topY, Color color)
        {
            var texture = _textRenderer.GetTextTexture(text, color);
            var position = new Vector2((960 - texture.Width) / 2, topY);
            _spriteBatch.Draw(texture, position, Color.White);
        }

        private void DrawCenteredTitleWithShadow(string text, int topY, Color color, Color shadowColor)
        {
            var texture = _textRenderer.GetTextTexture(text, color, 40f);
            var position = new Vector2((960 - texture.Width) / 2, topY);
            _spriteBatch.Draw(texture, position + new Vector2(4, 4), shadowColor);
            _spriteBatch.Draw(texture, position, color);
        }

        private void DrawRectangle(Rectangle rect, Color color)
        {
            _spriteBatch.Draw(_pixel, rect, color);
        }

        private void DrawTexture(Rectangle rect, Texture2D texture, Color color)
        {
            _spriteBatch.Draw(texture, rect, color);
        }

        private void DrawTexture(Rectangle rect, Texture2D texture)
        {
            _spriteBatch.Draw(texture, rect, Color.White);
        }

        private void DrawPauseMenu()
        {
            DrawRectangle(new Rectangle(0, 0, 960, 560), new Color(0, 0, 0, 180));
            DrawRectangle(PauseContinueRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseContinueRect, GameBorderColor);
            DrawText("Продолжить игру", new Vector2(PauseContinueRect.X + 10, PauseContinueRect.Y + 10), GameTextPink);

            DrawRectangle(PauseMenuRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseMenuRect, GameBorderColor);
            DrawText("Вернуться в меню", new Vector2(PauseMenuRect.X + 10, PauseMenuRect.Y + 10), GameTextPink);

            DrawRectangle(PauseExitRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseExitRect, GameBorderColor);
            DrawText("Выйти из игры", new Vector2(PauseExitRect.X + 10, PauseExitRect.Y + 10), GameTextPink);
        }

        private void DrawBorder(Rectangle rect, Color color)
        {
            DrawRectangle(new Rectangle(rect.X, rect.Y, rect.Width, 2), color);
            DrawRectangle(new Rectangle(rect.X, rect.Y + rect.Height - 2, rect.Width, 2), color);
            DrawRectangle(new Rectangle(rect.X, rect.Y, 2, rect.Height), color);
            DrawRectangle(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), color);
        }
    }
}
