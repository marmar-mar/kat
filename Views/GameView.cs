using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CatMergeRowPaw.Controllers;
using System.Collections.Generic;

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
        public Rectangle InventoryPanelRect { get; } = new Rectangle(700, 140, 120, 140);
        public Rectangle MenuCatRect { get; } = new Rectangle(360, 80, 240, 240);
        public Rectangle MatchButtonRect { get; } = new Rectangle(320, 240, 320, 70);
        public Rectangle MergeButtonRect { get; } = new Rectangle(320, 330, 320, 70);
        public Rectangle ExitButtonRect { get; } = new Rectangle(320, 420, 320, 70);
        public Rectangle BackButtonRect { get; } = new Rectangle(20, 20, 160, 50);
        public Rectangle LevelCompleteRect { get; } = new Rectangle(160, 200, 640, 220);
        public Rectangle LevelCompletePanelRect { get; } = new Rectangle(220, 110, 520, 360);
        public Rectangle InstructionRect { get; } = new Rectangle(20, 80, 160, 50);
        public Rectangle LevelNextRect { get; } = new Rectangle(310, 240, 340, 60);
        public Rectangle LevelMenuRect { get; } = new Rectangle(310, 315, 340, 60);
        public Rectangle LevelExitRect { get; } = new Rectangle(310, 390, 340, 60);
        public Rectangle PauseContinueRect { get; } = new Rectangle(270, 220, 420, 60);
        public Rectangle PauseMenuRect { get; } = new Rectangle(270, 290, 420, 60);
        public Rectangle PauseExitRect { get; } = new Rectangle(270, 360, 420, 60);
        public Rectangle Match3ConfirmDialogRect { get; } = new Rectangle(260, 140, 440, 300);
        public Rectangle ConfirmReturnGameRect { get; } = new Rectangle(320, 240, 320, 50);
        public Rectangle ConfirmReturnMenuRect { get; } = new Rectangle(320, 305, 320, 50);
        public Rectangle ConfirmExitGameRect { get; } = new Rectangle(320, 370, 320, 50);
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
                DrawMatchBoard(match3, selectedMatchCell, levelComplete, match3.GetAnimatingTiles(), controller);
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
            DrawCenteredText("Меню", BackButtonRect, GameTextPink);

            // Instruction button below Menu (for Merge mode)
            DrawRectangle(InstructionRect, new Color(0, 0, 0, 128));
            DrawBorder(InstructionRect, GameBorderColor);
            DrawCenteredTextFit("Инструкция", InstructionRect, GameTextPink, 20f);

            var mergeTitleRect = new Rectangle((960 - 240) / 2, 10, 240, 40);
            DrawRectangle(mergeTitleRect, new Color(0, 0, 0, 160));
            DrawBorder(mergeTitleRect, GameBorderColor);
            DrawCenteredText($"Уровень {merge.CurrentLevel}", mergeTitleRect, GameTextPink);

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

            if (merge.IsLevelComplete())
            {
                DrawMergeCompletePanel(merge);
            }

            // Draw instruction overlay for Merge mode if requested
            if (controller.ShowMergeInstruction)
            {
                DrawRectangle(new Rectangle(0, 0, 960, 560), new Color(0, 0, 0, 180));

                var lines = new[]
                {
                    "Вы попали в режим «Песочное поле»!",
                    "",
                    "Большая часть поля скрыта под слоем песка. Ваша задача — соединять котиков, которые находятся рядом с песчаными клетками.",
                    "Каждое такое соединение убирает песок и открывает нового котика из-под завала.",
                    "",
                    "Но будьте внимательны: открытые котики оказываются под замком! Чтобы снять замок, нужно соединить этого котика с его парой — таким же котиком на поле.",
                    "",
                    "Очистите всё поле от песка и раскройте всех котиков, чтобы пройти уровень!"
                };

                var textures = new List<Texture2D>();
                const float size = 18f;
                float totalHeight = 0f;
                float spacing = 8f;

                foreach (var line in lines)
                {
                    var tex = _textRenderer.GetTextTexture(line, GameTextPink, size);
                    textures.Add(tex);
                    totalHeight += tex.Height;
                }

                totalHeight += spacing * (textures.Count - 1);

                float startY = (560 - totalHeight) / 2f;
                for (int i = 0; i < textures.Count; i++)
                {
                    var tex = textures[i];
                    var pos = new Vector2((960 - tex.Width) / 2f, startY);
                    _spriteBatch.Draw(tex, pos, Color.White);
                    startY += tex.Height + spacing;
                }
            }
        }

        private void DrawMergeCompletePanel(Controllers.MergeController merge)
        {
            DrawRectangle(LevelCompletePanelRect, new Color(0, 0, 0, 200));
            DrawBorder(LevelCompletePanelRect, GameBorderColor);

            DrawCenteredText("Уровень пройден!", new Rectangle(LevelCompletePanelRect.X, LevelCompletePanelRect.Y + 24, LevelCompletePanelRect.Width, 32), GameTextPink);

            DrawRectangle(LevelNextRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelNextRect, GameBorderColor);
            DrawCenteredText(merge.IsFinalLevel ? "Это последний уровень" : "Следующий уровень", LevelNextRect, GameTextPink);

            DrawRectangle(LevelMenuRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelMenuRect, GameBorderColor);
            DrawCenteredText("Вернуться в меню", LevelMenuRect, GameTextPink);

            DrawRectangle(LevelExitRect, new Color(0, 0, 0, 128));
            DrawBorder(LevelExitRect, GameBorderColor);
            DrawCenteredText("Выйти из игры", LevelExitRect, GameTextPink);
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
            DrawRectangle(InventoryPanelRect, new Color(0, 0, 0, 180));
            DrawBorder(InventoryPanelRect, GameBorderColor);
            DrawCenteredText("Котики", new Rectangle(InventoryPanelRect.X, InventoryPanelRect.Y + 8, InventoryPanelRect.Width, 26), GameTextPink);

            var iconSize = 24;
            var iconSpacing = 28;
            var startX = InventoryPanelRect.X + 8;
            var startY = InventoryPanelRect.Y + 42;
            var drawCount = System.Math.Min(4, controller.CatInventory.Count);

            for (var i = 0; i < drawCount; i++)
            {
                var iconRect = new Rectangle(startX + (i % 2) * iconSpacing, startY + (i / 2) * iconSpacing, iconSize, iconSize);
                DrawTexture(iconRect, GetCatTexture(1));
                DrawBorder(iconRect, GameBorderColor);
            }

            DrawCenteredText(controller.UnplacedCatCount.ToString(), new Rectangle(InventoryPanelRect.X, InventoryPanelRect.Y + 110, InventoryPanelRect.Width, InventoryPanelRect.Height - 110), GameTextPink);
        }

        private void DrawMenu(bool hasCatReward)
        {
            _spriteBatch.Draw(_menuBackgroundTexture, new Rectangle(0, 0, 960, 560), Color.White);
            DrawCenteredTitle("Cat Merge Row Paw", 120, Color.Black);

            DrawRectangle(MatchButtonRect, new Color(0, 0, 0, 180));
            DrawBorder(MatchButtonRect, Color.Black);
            DrawCenteredText("Три в ряд", MatchButtonRect, GameTextPink);

            DrawRectangle(MergeButtonRect, new Color(0, 0, 0, 180));
            DrawBorder(MergeButtonRect, Color.Black);
            DrawCenteredText("Песочное поле", MergeButtonRect, GameTextPink);

            DrawRectangle(ExitButtonRect, new Color(0, 0, 0, 180));
            DrawBorder(ExitButtonRect, Color.Black);
            DrawCenteredText("Выйти из игры", ExitButtonRect, GameTextPink);
        }

        private void DrawLevelCompletePanel()
        {
            DrawRectangle(LevelCompletePanelRect, new Color(0, 0, 0, 200));
            DrawBorder(LevelCompletePanelRect, GameBorderColor);

            DrawCenteredText("Уровень пройден!", new Rectangle(LevelCompletePanelRect.X, LevelCompletePanelRect.Y + 24, LevelCompletePanelRect.Width, 32), GameTextPink);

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

        private void DrawMatch3ExitConfirmation()
        {
            DrawCenteredText("Вы уверены, что хотите выйти?", new Rectangle(260, 160, 440, 40), GameTextPink);
            DrawCenteredText("Прогресс не сохранится.", new Rectangle(260, 200, 440, 30), GameTextPink);

            DrawRectangle(ConfirmReturnGameRect, new Color(0, 0, 0, 128));
            DrawBorder(ConfirmReturnGameRect, GameBorderColor);
            DrawCenteredText("Вернуться в игру", ConfirmReturnGameRect, GameTextPink);

            DrawRectangle(ConfirmReturnMenuRect, new Color(0, 0, 0, 128));
            DrawBorder(ConfirmReturnMenuRect, GameBorderColor);
            DrawCenteredText("Вернуться в меню", ConfirmReturnMenuRect, GameTextPink);

            DrawRectangle(ConfirmExitGameRect, new Color(0, 0, 0, 128));
            DrawBorder(ConfirmExitGameRect, GameBorderColor);
            DrawCenteredText("Выйти из игры", ConfirmExitGameRect, GameTextPink);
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

        private void DrawMatchBoard(Match3Controller match3, Point? selectedCell, bool levelComplete, IEnumerable<Controllers.TileAnimation> animatingTiles, Controllers.GameController controller)
        {
            _spriteBatch.Draw(_matchBackgroundTexture, new Rectangle(0, 0, 960, 560), Color.White);
            DrawRectangle(BackButtonRect, new Color(0, 0, 0, 128));
            DrawBorder(BackButtonRect, GameBorderColor);
            DrawCenteredText("Меню", BackButtonRect, GameTextPink);

            // Instruction button below Menu
            DrawRectangle(InstructionRect, new Color(0, 0, 0, 128));
            DrawBorder(InstructionRect, GameBorderColor);
            DrawCenteredTextFit("Инструкция", InstructionRect, GameTextPink, 20f);

            var infoPanelHeight = 32;
            var levelPanelWidth = 180;
            var remainingPanelWidth = 312;
            var totalWidth = levelPanelWidth + remainingPanelWidth + 8;
            var infoPanelX = MatchBoardRect.X + (MatchBoardRect.Width - totalWidth) / 2;
            var levelPanel = new Rectangle(infoPanelX, 10, levelPanelWidth, infoPanelHeight);
            var remainingPanel = new Rectangle(infoPanelX + levelPanelWidth + 8, 10, remainingPanelWidth, infoPanelHeight);
            var scoreRect = new Rectangle(MatchBoardRect.X + (MatchBoardRect.Width - remainingPanelWidth) / 2, 50, remainingPanelWidth, infoPanelHeight);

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
                var inner = new Rectangle(LevelCompleteRect.X + 10, LevelCompleteRect.Y + 10, LevelCompleteRect.Width - 20, LevelCompleteRect.Height - 20);
                DrawRectangle(inner, new Color(0, 0, 0, 180));
                DrawBorder(inner, GameBorderColor);
                DrawCenteredText("Уровень пройден!", new Rectangle(inner.X, inner.Y + 20, inner.Width, 30), GameTextPink);
                DrawCenteredText("Вернитесь в меню и переходите на песочное поле!", new Rectangle(inner.X + 10, inner.Y + 70, inner.Width - 20, 80), GameTextPink);
            }
            else if (levelComplete && match3.CurrentLevel > 1)
            {
                DrawLevelCompletePanel();
            }

            // Draw instruction overlay if requested
            if (controller.ShowMatch3Instruction)
            {
                DrawRectangle(new Rectangle(0, 0, 960, 560), new Color(0, 0, 0, 180));

                var lines = new[]
                {
                    "Вы попали в режим «Три в ряд»!",
                    "Ваша задача — искать и соединять тройки одинаковых элементов-лапок.",
                    "Как только тройка собрана, она исчезает с поля, принося вам очки.",
                    "Чем больше комбинаций вы найдёте — тем быстрее очистите уровень и перейдёте дальше."
                };

                var textures = new List<Texture2D>();
                const float size = 18f;
                float totalHeight = 0f;
                float spacing = 8f;
                float maxWidth = 0f;

                foreach (var line in lines)
                {
                    var tex = _textRenderer.GetTextTexture(line, GameTextPink, size);
                    textures.Add(tex);
                    totalHeight += tex.Height;
                    if (tex.Width > maxWidth) maxWidth = tex.Width;
                }

                totalHeight += spacing * (textures.Count - 1);

                float startY = (560 - totalHeight) / 2f;
                for (int i = 0; i < textures.Count; i++)
                {
                    var tex = textures[i];
                    var pos = new Vector2((960 - tex.Width) / 2f, startY);
                    _spriteBatch.Draw(tex, pos, Color.White);
                    startY += tex.Height + spacing;
                }
            }
        }

        private void DrawCenteredTextFit(string text, Rectangle rect, Color color, float maxSize = 24f, float minSize = 10f)
        {
            // Try decreasing sizes until the text fits within rect width
            for (var size = maxSize; size >= minSize; size -= 1f)
            {
                var texture = _textRenderer.GetTextTexture(text, color, size);
                if (texture.Width <= rect.Width - 8)
                {
                    var position = new Vector2(rect.X + (rect.Width - texture.Width) / 2, rect.Y + (rect.Height - texture.Height) / 2);
                    _spriteBatch.Draw(texture, position, Color.White);
                    return;
                }
            }
            // Fallback: draw at min size
            var fallback = _textRenderer.GetTextTexture(text, color, minSize);
            var posFallback = new Vector2(rect.X + (rect.Width - fallback.Width) / 2, rect.Y + (rect.Height - fallback.Height) / 2);
            _spriteBatch.Draw(fallback, posFallback, Color.White);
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

        private void DrawCenteredTitleWithShadow(string text, int topY, Color color, Color shadowColor, float size = 24f)
        {
            var texture = _textRenderer.GetTextTexture(text, color, size);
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
            DrawCenteredText("Вы уверены, что хотите выйти?", new Rectangle(260, 120, 440, 40), GameTextPink);
            DrawCenteredText("Прогресс не сохранится.", new Rectangle(260, 165, 440, 30), GameTextPink);

            DrawRectangle(PauseContinueRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseContinueRect, GameBorderColor);
            DrawCenteredText("Вернуться в игру", PauseContinueRect, GameTextPink);

            DrawRectangle(PauseMenuRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseMenuRect, GameBorderColor);
            DrawCenteredText("Вернуться в меню", PauseMenuRect, GameTextPink);

            DrawRectangle(PauseExitRect, new Color(0, 0, 0, 128));
            DrawBorder(PauseExitRect, GameBorderColor);
            DrawCenteredText("Выйти из игры", PauseExitRect, GameTextPink);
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
