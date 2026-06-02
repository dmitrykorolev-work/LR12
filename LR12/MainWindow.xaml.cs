using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace LR12;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    const int NucleusRadius = 25;
    const int OrbitRadius = 300;
    const int ElectronRadius = 10;
    const int CanvasCenter = 256;

    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private readonly List<Ellipse> _electrons = new( 3 );
    private readonly TransformGroup[] _transformGroups = new TransformGroup[3];
    private readonly TranslateTransform[] _translateTransforms = new TranslateTransform[3];
    private readonly RotateTransform[] _rotateTransforms = new RotateTransform[3];

    public MainWindow()
    {
        InitializeComponent();

        InitializeNucleus();
        InitializeOrbits();
        InitializeElectrons();
        InitializeAnimation();

        MyCanvas.MouseDown += ( s, e ) =>
        {
            Debug.WriteLine( $"Mouse clicked at: {e.GetPosition( MyCanvas )}" );
            CaptureFrame();
        };
    }

    private void InitializeNucleus()
    {
        Ellipse nucleus = new()
        {
            Width = NucleusRadius * 2,
            Height = NucleusRadius * 2,
            Fill = Brushes.Red
        };

        Canvas.SetLeft( nucleus, CanvasCenter - NucleusRadius );
        Canvas.SetTop( nucleus, CanvasCenter - NucleusRadius );
        MyCanvas.Children.Add( nucleus );
    }

    private void InitializeOrbits()
    {
        for ( int i = 0; i < 3; i++ )
        {
            Ellipse orbit = new()
            {
                Width = OrbitRadius / 3,
                Height = OrbitRadius,
                Stroke = Brushes.Blue,
                StrokeThickness = 3,
                RenderTransform = new RotateTransform( i * 120, OrbitRadius / 6, OrbitRadius / 2 )
            };

            Canvas.SetLeft( orbit, CanvasCenter - OrbitRadius / 6 );
            Canvas.SetTop( orbit, CanvasCenter - OrbitRadius / 2 );
            MyCanvas.Children.Add( orbit );
        }
    }

    private void InitializeElectrons()
    {
        for ( int i = 0; i < 3; i++ )
        {
            Ellipse electron = new()
            {
                Width = ElectronRadius * 2,
                Height = ElectronRadius * 2,
                Fill = Brushes.Blue
            };

            Canvas.SetLeft( electron, CanvasCenter );
            Canvas.SetTop( electron, CanvasCenter );

            var translateTransform = new TranslateTransform();
            var rotateTransform = new RotateTransform( i * 120 );
            var transformGroup = new TransformGroup();

            transformGroup.Children.Add( translateTransform );
            transformGroup.Children.Add( rotateTransform );

            electron.RenderTransform = transformGroup;

            _electrons.Add( electron );
            _translateTransforms[i] = translateTransform;
            _rotateTransforms[i] = rotateTransform;
            _transformGroups[i] = transformGroup;

            MyCanvas.Children.Add( electron );
        }
    }

    private void InitializeAnimation()
    {
        DispatcherTimer timer = new()
        {
            Interval = TimeSpan.FromMilliseconds( 50 )
        };

        timer.Tick += OnTimerTick;
        timer.Start();
    }

    private void OnTimerTick( object? sender, EventArgs e )
    {
        double elapsed = _stopwatch.Elapsed.TotalSeconds;

        for ( int i = 0; i < 3; i++ )
        {
            double angle = elapsed * Math.PI;
            double offsetX = OrbitRadius / 6 * Math.Cos( angle ) - ElectronRadius;
            double offsetY = OrbitRadius / 2 * Math.Sin( angle ) - ElectronRadius;

            _translateTransforms[i].X = offsetX;
            _translateTransforms[i].Y = offsetY;
        }
    }

    private void CaptureFrame()
    {
        RenderTargetBitmap rtb = new( 
            (int) Math.Ceiling( MyCanvas.ActualWidth ),
            (int) Math.Ceiling( MyCanvas.ActualHeight ),
            96d, 96d, PixelFormats.Pbgra32 );

        rtb.Render( MyCanvas );

        PngBitmapEncoder encoder = new();
        encoder.Frames.Add( BitmapFrame.Create( rtb ) );
        
        using FileStream fs = new( "output.png", FileMode.Create );
            encoder.Save( fs );

        Debug.WriteLine( "Frame captured and saved as output.png" );
    }
}