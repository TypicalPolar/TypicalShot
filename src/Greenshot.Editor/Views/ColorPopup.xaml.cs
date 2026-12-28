/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom
 *
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Dapplo.Windows.User32;
using Dapplo.Windows.User32.Enums;
using Greenshot.Base.Core;
using Greenshot.Base.Languages;
using Greenshot.Base.Wpf;
using Greenshot.Editor.Controls;
using Color = System.Drawing.Color;
using MediaColor = System.Windows.Media.Color;

namespace Greenshot.Editor.Views
{
    /// <summary>
    /// The color picker of the options bar, right below its circle. Quick: the pinned, the standard and the recent colors, a click takes one.
    /// Full: also every other color, with sliders, numbers and the pipette, a change is shown on the capture right away.
    /// A right click (or the Apps key) on a color pins, unpins, copies or removes it.
    /// </summary>
    public partial class ColorPopup : Window
    {
        // The mouse can leave the circle for this long, on its way to the popup
        private static readonly TimeSpan LeaveDelay = TimeSpan.FromMilliseconds(300);

        // The space around the card for its shadow
        private const int ShadowSpace = 10;

        private readonly Rectangle _anchor;
        private readonly int _circleLeft;
        private readonly bool _allowsTransparent;
        private readonly ColorChoices _choices = new();
        private readonly PipetteDrag _pipette;
        private readonly DispatcherTimer _leaveTimer;
        private readonly Color _originalColor;
        private DateTime _lastInside = DateTime.UtcNow;
        private Color _color;
        private HsvColor _hsv;
        private bool _isUpdating;
        private bool _isFull;
        private bool _isMenuOpen;

        /// <summary>
        /// Another color was picked. The full picker raises this for every step while it is dragged.
        /// </summary>
        public event EventHandler<Color> ColorChanged;

        /// <param name="owner">The handle of the editor window</param>
        /// <param name="anchor">The color button on the screen in pixels, the popup opens below it</param>
        /// <param name="circleLeft">The left edge of the circle on the screen in pixels</param>
        /// <param name="title">The name of the color, e.g. "Fill"</param>
        /// <param name="allowsTransparent">Offer transparent too</param>
        /// <param name="color">The color which is used now</param>
        public ColorPopup(IntPtr owner, Rectangle anchor, int circleLeft, string title, bool allowsTransparent, Color color)
        {
            _anchor = anchor;
            _circleLeft = circleLeft;
            _allowsTransparent = allowsTransparent;
            _color = _originalColor = color;
            _hsv = HsvColor.FromColor(color);
            InitializeComponent();
            ThemeScope.SetTheme(this, EditorTheme.Current.Palette);
            TitleText.Text = title;
            HtmlLabel.Text = "HTML";
            RedLabel.Text = "R";
            GreenLabel.Text = "G";
            BlueLabel.Text = "B";
            OpacityLabel.Text = "%";
            if (owner != IntPtr.Zero)
            {
                new WindowInteropHelper(this).Owner = owner;
            }

            _pipette = new PipetteDrag(this, () => null, picked =>
            {
                SetColor(picked);
                Activate();
            });
            _leaveTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(60), DispatcherPriority.Input, (_, _) => CloseWhenLeft(), Dispatcher) { IsEnabled = false };
            Shade.SizeChanged += (_, _) => ShowColor(null);
            Hue.SizeChanged += (_, _) => ShowColor(null);
            SizeChanged += (_, _) => Place();
            Deactivated += (_, _) =>
            {
                if (!_isMenuOpen && !_pipette.IsDragging && !IsClosing)
                {
                    // Not in here: Windows is just activating another window, closing this one now would let it choose one of its own
                    IsClosing = true;
                    _ = Dispatcher.BeginInvoke(new Action(Close));
                }
            };
        }

        /// <summary>
        /// It lost the keyboard or a color was taken, the window goes in a moment
        /// </summary>
        public bool IsClosing { get; private set; }

        /// <summary>
        /// With the sliders and numbers
        /// </summary>
        public bool IsFull => _isFull;

        /// <summary>
        /// Show the picker
        /// </summary>
        /// <param name="isFull">With the sliders and numbers</param>
        /// <param name="activate">With the keyboard. Without it, the picker closes when the mouse leaves it</param>
        public void Show(bool isFull, bool activate)
        {
            ShowActivated = activate;
            ShowMode(isFull);
            Show();
            _leaveTimer.IsEnabled = !activate;
            if (activate)
            {
                Activate();
                MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            }
        }

        public void ShowMode(bool isFull)
        {
            _isFull = isFull;
            FullPart.Visibility = isFull ? Visibility.Visible : Visibility.Collapsed;
            QuickPart.Visibility = isFull ? Visibility.Collapsed : Visibility.Visible;
            if (isFull)
            {
                _leaveTimer?.Stop();
            }

            ShowChoices();
            ShowColor(null);
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            ((HwndSource)PresentationSource.FromVisual(this))?.AddHook(_pipette.Hook);
            Place();
        }

        protected override void OnClosed(EventArgs e)
        {
            IsClosing = true;
            _leaveTimer.Stop();
            _pipette.Close();
            if (_color.ToArgb() != _originalColor.ToArgb())
            {
                _choices.Use(_color);
            }

            base.OnClosed(e);
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            // Esc while the pipette is dragged only stops that
            if (!_pipette.IsDragging && e.Key is Key.Escape || e.Key is Key.Enter && Keyboard.FocusedElement is TextBox)
            {
                e.Handled = true;
                CloseOnce();
                return;
            }

            base.OnPreviewKeyDown(e);
        }

        private void CloseOnce()
        {
            if (IsClosing)
            {
                return;
            }

            IsClosing = true;
            // The editor gets the keyboard back, not the window which happens to be below
            if (IsActive && new WindowInteropHelper(this).Owner is var owner && owner != IntPtr.Zero)
            {
                User32Api.SetForegroundWindow(owner);
            }

            Close();
        }

        private void CloseWhenLeft()
        {
            var mouse = System.Windows.Forms.Cursor.Position;
            // A click in the popup gives it the keyboard, it closes when it loses that
            if (IsActive)
            {
                _leaveTimer.Stop();
                return;
            }

            if (_isMenuOpen || _anchor.Contains(mouse) || IsOver(mouse))
            {
                _lastInside = DateTime.UtcNow;
            }
            else if (DateTime.UtcNow - _lastInside > LeaveDelay)
            {
                CloseOnce();
            }
        }

        private bool IsOver(System.Drawing.Point mouse)
        {
            var topLeft = PointToScreen(new System.Windows.Point(0, 0));
            var bottomRight = PointToScreen(new System.Windows.Point(ActualWidth, ActualHeight));
            return mouse.X >= topLeft.X && mouse.X <= bottomRight.X && mouse.Y >= topLeft.Y && mouse.Y <= bottomRight.Y;
        }

        /// <summary>
        /// Below the button, moved to stay on its screen. In pixels: the screens can have different scalings.
        /// </summary>
        private void Place()
        {
            var handle = new WindowInteropHelper(this).Handle;
            if (handle == IntPtr.Zero)
            {
                return;
            }

            double scale = System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleX;
            int width = (int)Math.Ceiling(ActualWidth * scale), height = (int)Math.Ceiling(ActualHeight * scale);
            int space = (int)Math.Round(ShadowSpace * scale);
            var screen = System.Windows.Forms.Screen.FromRectangle(_anchor).WorkingArea;
            int left = Math.Max(screen.Left - space, Math.Min(_circleLeft - (int)(14 * scale) - space, screen.Right - width + space));
            int top = _anchor.Bottom + (int)(4 * scale) - space;
            if (top + height - space > screen.Bottom)
            {
                top = Math.Max(screen.Top - space, _anchor.Top - height + space);
            }

            User32Api.SetWindowPos(handle, IntPtr.Zero, left, top, 0, 0, WindowPos.SWP_NOSIZE | WindowPos.SWP_NOZORDER | WindowPos.SWP_NOACTIVATE);
        }

        #region Pinned, standard and recent colors

        private void ShowChoices()
        {
            PinnedPanel.Children.Clear();
            StandardPanel.Children.Clear();
            RecentPanel.Children.Clear();
            foreach (var color in _choices.Pinned)
            {
                PinnedPanel.Children.Add(CreateDot(color));
            }

            foreach (var color in ColorChoices.Standard)
            {
                StandardPanel.Children.Add(CreateDot(color, isStandard: true));
            }

            if (_allowsTransparent)
            {
                StandardPanel.Children.Add(CreateDot(Color.Transparent));
            }

            foreach (var color in _choices.Recent)
            {
                RecentPanel.Children.Add(CreateDot(color));
            }

            RecentHint.Visibility = RecentPanel.Children.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            PinnedHint.Visibility = PinnedPanel.Children.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            AutomationProperties.SetName(PinnedPanel, PinnedLabel.Text);
            AutomationProperties.SetName(StandardPanel, StandardLabel.Text);
            AutomationProperties.SetName(RecentPanel, RecentLabel.Text);
        }

        private RadioButton CreateDot(Color color, bool isStandard = false)
        {
            var dot = new RadioButton
            {
                Style = (Style)FindResource("ColorDotStyle"),
                Tag = color,
                GroupName = "ColorDots",
                Background = new SolidColorBrush(color.A == 0 ? Colors.White : ToMedia(color)),
                IsChecked = color.ToArgb() == _color.ToArgb() || color.A == 0 && _color.A == 0
            };
            AutomationProperties.SetName(dot, NameOf(color));
            dot.MouseEnter += (_, _) => NameText.Text = NameOf(color);
            dot.MouseLeave += (_, _) => NameText.Text = NameOf(_color);
            dot.GotKeyboardFocus += (_, _) => NameText.Text = NameOf(color);
            dot.PreviewKeyDown += (_, e) =>
            {
                if (e.Key is Key.Enter)
                {
                    e.Handled = true;
                    Take(color);
                }
            };
            // Not Checked: the arrow keys move through the colors without taking one
            dot.Click += (_, _) => Take(color);
            if (color.A == 0)
            {
                dot.Content = new System.Windows.Shapes.Line { X1 = 3, Y1 = 18, X2 = 18, Y2 = 3, StrokeThickness = 2, Stroke = new SolidColorBrush(MediaColor.FromRgb(229, 52, 43)) };
                return dot;
            }

            dot.ContextMenu = CreateMenu(color, canRemove: !isStandard);
            return dot;
        }

        private void Take(Color color)
        {
            SetColor(color);
            CloseOnce();
        }

        private ContextMenu CreateMenu(Color color, bool canRemove)
        {
            var menu = new ContextMenu { Style = (Style)FindResource("GreenshotContextMenuStyle") };
            bool isPinned = _choices.IsPinned(color);
            Add(isPinned ? Texts.Editor.UnpinColor : Texts.Editor.PinColor, isPinned ? "PinOff" : "Pin", () =>
            {
                if (isPinned)
                {
                    _choices.Unpin(color);
                }
                else
                {
                    _choices.Pin(color);
                }
            }).IsEnabled = isPinned || _choices.CanPin;
            Add(string.Format(Texts.Editor.CopyColor, NameOf(color)), "Copy", () => ClipboardHelper.SetClipboardData(NameOf(color)));
            if (canRemove)
            {
                menu.Items.Add(new Separator { Style = (Style)FindResource("GreenshotMenuSeparatorStyle") });
                Add(Texts.Editor.RemoveColor, "Close", () => _choices.Remove(color));
            }

            menu.Opened += (_, _) => _isMenuOpen = true;
            menu.Closed += (_, _) =>
            {
                _isMenuOpen = false;
                _lastInside = DateTime.UtcNow;
            };
            return menu;

            MenuItem Add(string text, string symbol, Action action)
            {
                var item = new MenuItem
                {
                    Header = text,
                    Icon = new SymbolIcon { Symbol = symbol, Width = 16, Height = 16 },
                    Style = (Style)FindResource("GreenshotMenuItemStyle")
                };
                item.Click += (_, _) =>
                {
                    action();
                    ShowChoices();
                };
                menu.Items.Add(item);
                return item;
            }
        }

        private void PinButtonClick(object sender, RoutedEventArgs e)
        {
            _choices.Pin(_color);
            ShowChoices();
            ShowColor(null);
        }

        private void MoreColorsClick(object sender, RoutedEventArgs e)
        {
            ShowMode(isFull: true);
            Activate();
        }

        #endregion

        #region Every color

        /// <summary>
        /// Another color, <paramref name="hsv"/> when it comes from the sliders: gray has no hue, the slider would jump
        /// </summary>
        private void SetColor(Color color, HsvColor? hsv = null, object source = null)
        {
            _hsv = hsv ?? HsvColor.FromColor(color);
            bool isChanged = _color.ToArgb() != color.ToArgb();
            _color = color;
            ShowColor(source);
            if (isChanged)
            {
                ColorChanged?.Invoke(this, color);
            }
        }

        private void ShowColor(object source)
        {
            if (_isUpdating)
            {
                return;
            }

            _isUpdating = true;
            try
            {
                NameText.Text = NameOf(_color);
                if (!_isFull)
                {
                    return;
                }

                PinButton.IsEnabled = _color.A > 0 && _choices.CanPin && !_choices.IsPinned(_color);
                var opaque = ToMedia(Color.FromArgb(255, _color));
                Shade.Background = new SolidColorBrush(ToMedia(new HsvColor(_hsv.Hue, 1, 1).ToColor()));
                ShadeThumb.Fill = new SolidColorBrush(opaque);
                Canvas.SetLeft(ShadeThumb, _hsv.Saturation * Shade.ActualWidth);
                Canvas.SetTop(ShadeThumb, (1 - _hsv.Value) * Shade.ActualHeight);
                HueThumb.Fill = Shade.Background;
                Canvas.SetLeft(HueThumb, _hsv.Hue / 360 * Hue.ActualWidth);
                OpacityFill.Background = new LinearGradientBrush(MediaColor.FromArgb(0, opaque.R, opaque.G, opaque.B), opaque, 0);
                OpacityThumb.Fill = new SolidColorBrush(opaque);
                Canvas.SetLeft(OpacityThumb, _color.A / 255d * Opacities.ActualWidth);

                SetText(HtmlBox, $"{_color.R:X2}{_color.G:X2}{_color.B:X2}");
                SetText(RedBox, _color.R.ToString(CultureInfo.InvariantCulture));
                SetText(GreenBox, _color.G.ToString(CultureInfo.InvariantCulture));
                SetText(BlueBox, _color.B.ToString(CultureInfo.InvariantCulture));
                SetText(OpacityBox, PercentOf(_color.A).ToString(CultureInfo.InvariantCulture));
            }
            finally
            {
                _isUpdating = false;
            }

            void SetText(TextBox box, string text)
            {
                // Not the field the user is typing in
                if (!ReferenceEquals(box, source))
                {
                    box.Text = text;
                }
            }
        }

        private void HtmlTextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_isUpdating && TryParse(HtmlBox.Text, VisibleAlpha, out var color))
            {
                SetColor(color, source: sender);
            }
        }

        /// <summary>
        /// "FF8000", "#F80", "80FF8000" with the opacity in front, or a name like "Orange"
        /// </summary>
        internal static bool TryParse(string text, int alpha, out Color color)
        {
            color = Color.Empty;
            text = text.Trim().TrimStart('#');
            if (uint.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint number))
            {
                switch (text.Length)
                {
                    case 3:
                        color = Color.FromArgb(alpha, (int)(number >> 8) * 17, (int)(number >> 4 & 15) * 17, (int)(number & 15) * 17);
                        return true;
                    case 6:
                        color = Color.FromArgb(alpha, Color.FromArgb((int)number));
                        return true;
                    case 8:
                        color = Color.FromArgb(unchecked((int)number));
                        return true;
                    default:
                        return false;
                }
            }

            if (!Enum.TryParse(text, true, out KnownColor known) || !Enum.IsDefined(typeof(KnownColor), known))
            {
                return false;
            }

            color = Color.FromArgb(Color.FromKnownColor(known).ToArgb());
            return true;
        }

        private void NumberTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating || !Read(RedBox, 255, out int red) || !Read(GreenBox, 255, out int green) || !Read(BlueBox, 255, out int blue) || !Read(OpacityBox, 100, out int opacity))
            {
                return;
            }

            // The percents are rounded, the opacity only changes when its field does
            int alpha = ReferenceEquals(sender, OpacityBox) ? (int)Math.Round(opacity * 2.55) : VisibleAlpha;
            SetColor(Color.FromArgb(alpha, red, green, blue), source: sender);

            static bool Read(TextBox box, int maximum, out int number)
            {
                bool isNumber = int.TryParse(box.Text, NumberStyles.None, CultureInfo.InvariantCulture, out number);
                number = Math.Min(number, maximum);
                return isNumber;
            }
        }

        // Another color than transparent is meant to be seen
        private int VisibleAlpha => _color.A == 0 ? 255 : _color.A;

        private void ShadeMouseDown(object sender, MouseButtonEventArgs e) => StartDrag(Shade, e, ShadeMouseMove);

        private void HueMouseDown(object sender, MouseButtonEventArgs e) => StartDrag(Hue, e, HueMouseMove);

        private void OpacityMouseDown(object sender, MouseButtonEventArgs e) => StartDrag(Opacities, e, OpacityMouseMove);

        private static void StartDrag(Border slider, MouseButtonEventArgs e, MouseEventHandler move)
        {
            slider.CaptureMouse();
            move(slider, e);
            e.Handled = true;
        }

        private void DragMouseUp(object sender, MouseButtonEventArgs e) => ((UIElement)sender).ReleaseMouseCapture();

        private void ShadeMouseMove(object sender, MouseEventArgs e)
        {
            if (Shade.IsMouseCaptured)
            {
                var position = Position(Shade, e);
                SetHsv(new HsvColor(_hsv.Hue, position.X, 1 - position.Y));
            }
        }

        private void HueMouseMove(object sender, MouseEventArgs e)
        {
            if (Hue.IsMouseCaptured)
            {
                SetHsv(new HsvColor(Position(Hue, e).X * 359.9, _hsv.Saturation, _hsv.Value));
            }
        }

        private void OpacityMouseMove(object sender, MouseEventArgs e)
        {
            if (Opacities.IsMouseCaptured)
            {
                SetColor(Color.FromArgb((int)Math.Round(Position(Opacities, e).X * 255), _color), _hsv);
            }
        }

        private void SetHsv(HsvColor hsv) => SetColor(hsv.ToColor(VisibleAlpha), hsv);

        // From 0 to 1
        private static System.Windows.Point Position(FrameworkElement slider, MouseEventArgs e)
        {
            var position = e.GetPosition(slider);
            return new System.Windows.Point(Math.Max(0, Math.Min(1, position.X / slider.ActualWidth)), Math.Max(0, Math.Min(1, position.Y / slider.ActualHeight)));
        }

        private void PipetteMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            _pipette.Start();
        }

        #endregion

        private static string NameOf(Color color)
        {
            if (color.A == 0)
            {
                return Texts.Editor.ColorTransparent;
            }

            string name = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            return color.A == 255 ? name : $"{name}, {PercentOf(color.A)} %";
        }

        private static int PercentOf(int alpha) => (alpha * 100 + 127) / 255;

        private static MediaColor ToMedia(Color color) => MediaColor.FromArgb(color.A, color.R, color.G, color.B);
    }
}
