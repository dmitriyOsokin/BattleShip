using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SeaBattleApp.UI
{
    /// <summary>Меняет оформление кнопки при наведении, выборе и нажатии.</summary>
    internal sealed class ButtonSkin
    {
        private static readonly Image Normal = LoadSkin("default");
        private static readonly Image Hover = LoadSkin("hover");
        private static readonly Image Pressed = LoadSkin("pressed");
        private static readonly Image Disabled = LoadSkin("disabled");
        private readonly Button _button;
        private bool _down, _hovered;

        /// <summary>Находит кнопки на форме и внутри вложенных панелей и подключает их оформление.</summary>
        public static void Attach(Control root)
        {
            foreach (Control child in root.Controls)
            {
                var button = child as Button;
                if (button != null) new ButtonSkin(button);
                else if (child.HasChildren) Attach(child); // Ищем кнопки и внутри этого элемента.
            }
        }

        /// <summary>Включает или снимает постоянную подсветку выбранной кнопки.</summary>
        public static void SetSelected(Button button, bool value)
        {
            if (button.IsDisposed || button.Disposing || Equals(button.Tag, "Selected") == value) return;
            button.Tag = value ? "Selected" : null; // Запоминаем выбор в свойстве самой кнопки.
            button.Invalidate();
        }

        /// <summary>Подключает события мыши и следит за доступностью одной кнопки.</summary>
        private ButtonSkin(Button button)
        {
            _button = button;
            button.Paint += Paint;
            button.MouseEnter += (s, e) => { _hovered = true; Redraw(); };
            button.MouseLeave += (s, e) => { _hovered = false; Redraw(); };
            button.MouseDown += (s, e) => { _down = e.Button == MouseButtons.Left; Redraw(); };
            button.MouseUp += (s, e) => { _down = false; Redraw(); };
            // Если мышь отпустили за пределами кнопки, убираем эффект нажатия.
            button.MouseCaptureChanged += (s, e) =>
            {
                if (!button.IsDisposed && !button.Disposing && !button.Capture) { _down = false; Redraw(); }
            };
            button.EnabledChanged += (s, e) => { _down = _hovered = false; Redraw(); };
        }

        /// <summary>Обновляет кнопку, только если она ещё существует.</summary>
        private void Redraw()
        {
            // При выходе в меню форма может закрыться раньше, чем закончится событие мыши.
            if (!_button.IsDisposed && !_button.Disposing) _button.Invalidate();
        }

        /// <summary>Читает картинку нужного состояния кнопки из ресурсов программы.</summary>
        private static Image LoadSkin(string state)
        {
            try
            {
                // Имена встроенных картинок заданы в файле проекта КОРАБЛИ.csproj.
                using (Stream stream = typeof(ButtonSkin).Assembly.GetManifestResourceStream("Aqua." + state + ".png"))
                {
                    if (stream == null) return null;
                    using (Image image = Image.FromStream(stream)) return new Bitmap(image);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is OutOfMemoryException ||
                ex is System.Runtime.InteropServices.ExternalException)
            {
                System.Diagnostics.Trace.TraceWarning("Ошибка оформления кнопки: {0}", ex.Message);
                return null;
            }
        }

        /// <summary>Выбирает фон кнопки, рисует подпись и показывает выбранное состояние.</summary>
        private void Paint(object sender, PaintEventArgs e)
        {
            if (_button.IsDisposed || _button.Disposing) return;
            Rectangle area = _button.ClientRectangle;
            if (area.Width < 4 || area.Height < 4) return;
            bool enabled = _button.Enabled;
            bool selected = Equals(_button.Tag, "Selected");
            bool pressed = enabled && _down && _hovered;
            // Сначала проверяем доступность кнопки, затем нажатие, наведение и выбор.
            Image image = !enabled ? Disabled : pressed ? Pressed : _hovered || selected ? Hover : Normal;
            if (image == null) return;
            e.Graphics.Clear(_button.Parent == null ? Color.FromArgb(7, 23, 35) : _button.Parent.BackColor);
            e.Graphics.DrawImage(image, area);
            if (enabled && selected) // Подчёркиваем выбранную кнопку.
            {
                using (var pen = new Pen(Color.FromArgb(80, 238, 191), 3f))
                    e.Graphics.DrawLine(pen, area.Width / 4, area.Height - 4, area.Width * 3 / 4, area.Height - 4);
            }
            if (pressed) area.Offset(0, 1); // Сдвигаем надпись на пиксель вниз.
            TextRenderer.DrawText(e.Graphics, _button.Text, _button.Font, area,
                enabled ? _button.ForeColor : Color.FromArgb(174, 195, 204),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            // При управлении с клавиатуры показываем рамку на активной кнопке.
            if (_button.Focused && SystemInformation.MenuAccessKeysUnderlined && area.Width > 16 && area.Height > 12)
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(area, -7, -5), Color.White, Color.Black);
        }
    }
}
