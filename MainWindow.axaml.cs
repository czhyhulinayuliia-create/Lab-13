using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using System;

namespace Lab13
{
    public partial class MainWindow : Window
    {
        private Canvas _canvas;
        private DispatcherTimer _timer;
        private int _currentFrame = 0;
        private const int TotalFrames = 8; // 8 кадрів анімації ходьби
        private double _characterX = 50;   // Початкова координата по X

        public MainWindow()
        {
            InitializeComponent();

            _canvas = new Canvas { Background = Brushes.White };
            this.Content = _canvas;

            // Налаштування таймера для зміни кадрів (інтервал 120 мс)
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(120);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void InitializeComponent()
        {
            this.Title = "Лаб 13. Спрайт анімація. Жигуліна Ю.";
            this.Width = 600;
            this.Height = 400;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Очищуємо полотно перед малюванням нового кадру
            _canvas.Children.Clear();

            // Розрахунок руху персонажа вперед
            _characterX += 6;
            if (_characterX > this.Width) _characterX = -50; // Повернення на початок при виході за межі

            // Малюємо поточний кадр спрайту
            DrawSpriteFrame(_characterX, 200, _currentFrame);

            // Перехід до наступного кадру (циклічно від 0 до 7)
            _currentFrame = (_currentFrame + 1) % TotalFrames;
        }

        // Процедурне малювання кадрів анімації (Емуляція спрайт-листа)
        private void DrawSpriteFrame(double x, double y, int frame)
        {
            // Тіло/Одежа
            var body = new Rectangle { Width = 30, Height = 50, Fill = Brushes.DarkBlue, Stroke = Brushes.Black, StrokeThickness = 2 };
            Canvas.SetLeft(body, x); Canvas.SetTop(body, y);
            _canvas.Children.Add(body);

            // Голова
            var head = new Ellipse { Width = 26, Height = 26, Fill = Brushes.PeachPuff, Stroke = Brushes.Black, StrokeThickness = 2 };
            Canvas.SetLeft(head, x + 2); Canvas.SetTop(head, y - 26);
            _canvas.Children.Add(head);

            // Очі (анімація моргання на 4-му кадрі)
            if (frame != 4)
            {
                var eye = new Ellipse { Width = 4, Height = 4, Fill = Brushes.Black };
                Canvas.SetLeft(eye, x + 16); Canvas.SetTop(eye, y - 18);
                _canvas.Children.Add(eye);
            }

            // Математичний розрахунок положення ніг залежно від кадру (синусоїдальний зсув кута)
            double legPhase = (frame * (2 * Math.PI / TotalFrames));
            double leg1Offset = Math.Sin(legPhase) * 15;
            double leg2Offset = -Math.Sin(legPhase) * 15;

            // Ліва нога
            var leg1 = new Line { StartPoint = new Point(x + 8, y + 50), EndPoint = new Point(x + 8 + leg1Offset, y + 75), Stroke = Brushes.Black, StrokeThickness = 4 };
            _canvas.Children.Add(leg1);

            // Права нога
            var leg2 = new Line { StartPoint = new Point(x + 22, y + 50), EndPoint = new Point(x + 22 + leg2Offset, y + 75), Stroke = Brushes.Black, StrokeThickness = 4 };
            _canvas.Children.Add(leg2);

            // Руки, що рухаються в такт ходьбі
            var arm1 = new Line { StartPoint = new Point(x + 2, y + 5), EndPoint = new Point(x - 5 - leg1Offset, y + 30), Stroke = Brushes.Black, StrokeThickness = 3 };
            _canvas.Children.Add(arm1);
        }
    }
}