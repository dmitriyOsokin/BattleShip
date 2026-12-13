using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace SeaBattleApp.UI
{
    /// <summary>Загружает картинки из папки assets и рисует их на поле.</summary>
    internal static class GameAssets
    {
        private static readonly string AssetDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
        private static readonly Image ShipSheet = Load("IMG_2631.jpeg");
        private static readonly Image Mine = Load("underwater-mine-clipart-md.png");
        private static readonly Image Explosion = Load("explosion0.png");
        private static readonly Image SplashSheet = Load("splash.jpg");

        // На общей картинке пять кораблей. По длине находим прямоугольник нужного корабля.
        // Четыре числа задают отступ слева, отступ сверху, ширину и высоту в пикселях.
        private static readonly Dictionary<int, Rectangle> ShipFrames = new Dictionary<int, Rectangle>
        {
            { 1, new Rectangle(47, 1542, 150, 112) },
            { 2, new Rectangle(101, 1336, 300, 170) },
            { 3, new Rectangle(91, 1133, 463, 178) },
            { 4, new Rectangle(70, 850, 670, 185) },
            { 5, new Rectangle(33, 24, 934, 226) }
        };

        /// <summary>Загружает копию изображения в память. Если файл недоступен, возвращает null.</summary>
        private static Image Load(string fileName)
        {
            string path = Path.Combine(AssetDirectory, fileName);
            try
            {
                // Создаём отдельную копию, чтобы сразу освободить исходный файл.
                using (Image source = Image.FromFile(path)) return new Bitmap(source);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException)
            {
                System.Diagnostics.Trace.TraceWarning("Ошибка изображения {0}: {1}", fileName, ex.Message);
                return null;
            }
        }

        /// <summary>Проверяет, есть ли картинка корабля нужной длины.</summary>
        public static bool HasShipSprite(int length) => ShipSheet != null && ShipFrames.ContainsKey(length);

        /// <summary>Выбирает корабль по длине и поворачивает его для вертикальной расстановки.</summary>
        public static void DrawShip(Graphics graphics, int length, RectangleF bounds, bool horizontal)
        {
            if (!HasShipSprite(length)) return;
            Rectangle source = ShipFrames[length]; // Границы корабля на исходной картинке.
            using (var attributes = new ImageAttributes())
            {
                // Делаем голубой фон исходной картинки прозрачным, чтобы была видна вода на поле.
                attributes.SetColorKey(Color.FromArgb(82, 140, 168), Color.FromArgb(168, 222, 255));
                if (horizontal)
                    DrawCropped(graphics, ShipSheet, bounds, source, attributes);
                else
                {
                    var state = graphics.Save();
                    // Переносим начало координат в центр корабля и поворачиваем его вокруг этой точки.
                    graphics.TranslateTransform(bounds.Left + bounds.Width / 2f, bounds.Top + bounds.Height / 2f);
                    graphics.RotateTransform(90f);
                    var rotated = new RectangleF(-bounds.Height / 2f, -bounds.Width / 2f, bounds.Height, bounds.Width);
                    DrawCropped(graphics, ShipSheet, rotated, source, attributes);
                    graphics.Restore(state); // Отменяем поворот для следующих рисунков.
                }
            }
        }

        /// <summary>Рисует мину. Если картинки нет, заменяет её серым кругом.</summary>
        public static void DrawMine(Graphics graphics, RectangleF bounds)
        {
            if (Mine != null) graphics.DrawImage(Mine, bounds);
            else graphics.FillEllipse(Brushes.SlateGray, bounds);
        }

        /// <summary>Показывает взрыв или оранжевый круг, если картинка недоступна.</summary>
        public static void DrawExplosion(Graphics graphics, RectangleF bounds)
        {
            if (Explosion != null) graphics.DrawImage(Explosion, bounds);
            else graphics.FillEllipse(Brushes.OrangeRed, bounds);
        }

        /// <summary>Рисует всплеск воды в клетке промаха.</summary>
        public static void DrawSplash(Graphics graphics, RectangleF bounds)
        {
            if (SplashSheet == null)
            {
                graphics.DrawEllipse(Pens.AliceBlue, bounds);
                return;
            }
            // Выбираем один кадр из второго ряда картинки со всплесками.
            var frame = new Rectangle(247, 132, 245, 128);
            using (var attributes = new ImageAttributes())
            {
                // Убираем серый фон вокруг брызг.
                attributes.SetColorKey(Color.FromArgb(142, 142, 142), Color.FromArgb(172, 172, 172));
                DrawCropped(graphics, SplashSheet, bounds, frame, attributes);
            }
        }

        /// <summary>Вырезает нужный участок картинки и вписывает его в отведённое место на поле.</summary>
        private static void DrawCropped(Graphics graphics, Image image, RectangleF destination, Rectangle source, ImageAttributes attributes)
        {
            Rectangle target = Rectangle.Round(destination);
            graphics.DrawImage(image, target, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }
    }
}
