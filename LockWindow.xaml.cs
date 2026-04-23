using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace DeskGuard
{
    public partial class LockWindow : Window
    {
        private string _correctPin;
        private int _timeout;
        private int _maxAttempts;
        private int _attemptsUsed = 0;
        private int _currentTime;
        private DateTime _lockStartTime;
        private DispatcherTimer _timer;
        private bool _isIntruderCaptured = false;
        private KeyboardHook _hook;
        private System.Windows.Point _initialMousePosition;
        private bool _hasInitialPosition = false;

        public LockWindow(string pin, int timeout, int maxAttempts)
        {
            InitializeComponent();
            _correctPin = pin;
            _timeout = timeout;
            _maxAttempts = maxAttempts;
            _currentTime = timeout;
            _lockStartTime = DateTime.Now;

            // Tirar o print do ecrã antes de mostrar a janela
            CaptureScreen();

            // Posicionar o overlay no ecrã principal
            PositionOverlayOnPrimaryScreen();

            // Configurar Timer
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            // Hooks de Teclado
            _hook = new KeyboardHook();
            _hook.Hook();

            // Eventos de interação global na janela
            this.MouseMove += OnMouseMove;
            this.KeyDown += OnInteraction;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            var currentPos = e.GetPosition(this);

            if (!_hasInitialPosition)
            {
                _initialMousePosition = currentPos;
                _hasInitialPosition = true;
                return;
            }

            // Só ativa se o rato se mexer mais de 10 pixéis (evitar micro-movimentos ou trepidação)
            if (Math.Abs(currentPos.X - _initialMousePosition.X) > 10 || 
                Math.Abs(currentPos.Y - _initialMousePosition.Y) > 10)
            {
                OnInteraction(sender, e);
            }
        }

        private void PositionOverlayOnPrimaryScreen()
        {
            // O ecrã principal tem coordenadas 0,0 a PrimaryScreenWidth, PrimaryScreenHeight
            // A janela cobre a VirtualScreen (VirtualScreenLeft, VirtualScreenTop)
            
            double primaryWidth = SystemParameters.PrimaryScreenWidth;
            double primaryHeight = SystemParameters.PrimaryScreenHeight;
            double virtualLeft = SystemParameters.VirtualScreenLeft;
            double virtualTop = SystemParameters.VirtualScreenTop;

            double overlayWidth = PinOverlay.Width;
            double overlayHeight = PinOverlay.Height;

            // Calcular X e Y no Canvas para ficar centrado no ecrã principal
            double canvasX = (primaryWidth - overlayWidth) / 2 - virtualLeft;
            double canvasY = (primaryHeight - overlayHeight) / 2 - virtualTop;

            System.Windows.Controls.Canvas.SetLeft(PinOverlay, canvasX);
            System.Windows.Controls.Canvas.SetTop(PinOverlay, canvasY);
        }

        private void CaptureScreen()
        {
            int left = (int)SystemParameters.VirtualScreenLeft;
            int top = (int)SystemParameters.VirtualScreenTop;
            int width = (int)SystemParameters.VirtualScreenWidth;
            int height = (int)SystemParameters.VirtualScreenHeight;

            // Ajustar a janela para cobrir todos os monitores
            this.Left = left;
            this.Top = top;
            this.Width = width;
            this.Height = height;

            using (Bitmap bmp = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(left, top, 0, 0, bmp.Size);
                }
                BackgroundImage.Source = BitmapToImageSource(bmp);
            }
        }

        private BitmapImage BitmapToImageSource(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, ImageFormat.Png);
                memory.Position = 0;
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                return bitmapImage;
            }
        }

        private void OnInteraction(object sender, EventArgs e)
        {
            // Ignorar interações nos primeiros 500ms para evitar falsos positivos
            if ((DateTime.Now - _lockStartTime).TotalMilliseconds < 500) return;

            if (PinOverlay.Visibility != Visibility.Visible)
            {
                PinOverlay.Visibility = Visibility.Visible;
                PinInput.Focus();
                StartTimer();
            }
        }

        private void StartTimer()
        {
            _currentTime = _timeout;
            TimerText.Text = $"Time remaining: {_currentTime}s";
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _currentTime--;
            TimerText.Text = $"Time remaining: {_currentTime}s";

            if (_currentTime <= 0)
            {
                _timer.Stop();
                CaptureIntruder("Time expired!");
            }
        }

        private void Unlock_Click(object sender, RoutedEventArgs e)
        {
            VerifyPin();
        }

        private void PinInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                VerifyPin();
            }
        }

        private void VerifyPin()
        {
            if (PinInput.Password == _correctPin)
            {
                _timer.Stop();
                _hook.Unhook();
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                _attemptsUsed++;
                StatusText.Text = $"Incorrect PIN! Attempts: {_attemptsUsed}/{_maxAttempts}";
                PinInput.Password = "";
                
                if (_attemptsUsed >= _maxAttempts)
                {
                    _timer.Stop();
                    CaptureIntruder("Max attempts reached!");
                }
            }
        }

        private void CaptureIntruder(string reason)
        {
            if (_isIntruderCaptured) return;
            _isIntruderCaptured = true;

            StatusText.Text = reason + " PHOTO TAKEN.";
            StatusText.Foreground = System.Windows.Media.Brushes.Red;

            // Capturar foto da webcam
            var photo = WebcamCapture.Capture();
            if (photo != null)
            {
                BackgroundImage.Source = photo;
            }
            
            // Resetar o timer ou mantê-lo parado? O user quer que continue a pedir o pin.
            // Vou dar mais uma chance de inserir o pin ou manter bloqueado?
            // "e continua a pedir o pin" -> vou deixar o pin overlay aberto.
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Impedir fechar a janela se não for pelo PIN correto
            if (this.DialogResult != true)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }
    }
}
