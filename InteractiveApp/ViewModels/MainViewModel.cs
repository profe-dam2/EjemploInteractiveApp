using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteractiveApp.Services;


namespace InteractiveApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _text = "App para reconocimiento de voz";
    [ObservableProperty] private string _photoPath = string.Empty;
    [ObservableProperty] private bool _isRecord;
    private bool okV, okG, okL, okR, okC;

    [ObservableProperty] private bool isLevelOk;


    public MainViewModel()
    {
    }

    [RelayCommand]
    public void Scroll(VectorEventArgs e)
    {
        if (IsLevelOk)
        {
            return;
        }
        
        if (e.Source is not Thumb thumb)
            return;

        if (thumb.RenderTransform is not TranslateTransform t)
        {
            t = new TranslateTransform();
            thumb.RenderTransform = t;
        }

        t.X += e.Vector.X;
        t.Y += e.Vector.Y;
    }

    [RelayCommand]
    private void DragCompleted(VectorEventArgs e)
    {
        if (IsLevelOk)
        {
            return;
        }

        if (e.Source is not Thumb thumb)
            return;

        if (thumb.RenderTransform is not TranslateTransform t)
        {
            t = new TranslateTransform();
            thumb.RenderTransform = t;
        }

        string letra = thumb.Name;

        var window = TopLevel.GetTopLevel(thumb);
        var borderPos = thumb.TranslatePoint(new Point(0, 0), window);
        var borderRect = new Rect(borderPos.Value, thumb.Bounds.Size);
        var view = thumb.FindAncestorOfType<UserControl>();

        var dropZone = view.FindControl<Border>("Hueco" + letra);

        var zonePos = dropZone.TranslatePoint(new Point(0, 0), window);
        var zoneRect = new Rect(zonePos.Value, dropZone.Bounds.Size);

        bool entro = borderRect.Intersects(zoneRect);

        if (entro)
        {
            Console.WriteLine("OK");
        }
        else
        {
            Console.WriteLine("NO OK");
            
        }

        
        bool entroEnAlgunaZona = false;

        string[] letras = { "C", "L", "R", "V", "G" };

        foreach (var l in letras)
        {
            var zona = view.FindControl<Border>("Hueco" + l);
            var pos = zona.TranslatePoint(new Point(0, 0), window);
            var rect = new Rect(pos.Value, zona.Bounds.Size);

            if (borderRect.Intersects(rect))
            {
                entroEnAlgunaZona = true;
                break;
            }
        }
        

        switch (letra)
        {
            case "C":
                okC = entro;
                break;
            case "L":
                okL = entro;
                break;
            case "R":
                okR = entro;
                break;
            case "V":
                okV = entro;
                break;
            case "G":
                okG = entro;
                break;
        }

        IsLevelOk = okC && okL && okR && okV && okG;


        if (entro)
        {
            if (letra == "L")
                AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/leon.mp3");
            else if (letra == "C")
                AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/cerdo.mp3");
            else if (letra == "R")
                AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/perro.mp3");
            else if (letra == "V")
                AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/vaca.mp3");
            else if (letra == "G")
                AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/gato.mp3");
        }else if (entroEnAlgunaZona)
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/errorletra.mp3");
        }
    }

    [RelayCommand]
    public void Tap(string letra)
    {
        if (IsLevelOk)
        {
            return;
        }
        AppServices.AudioPlayer.PlayFromAsset("avares://InteractiveApp/Assets/"+letra+".mp3");
    }
    
    [RelayCommand]
    public async Task TakePhotoAsync()
    {
        if (!await AppServices.CameraPermission.EnsurePermissionAsync())
        {
            Text = "Sin permiso cámara";
            return;
        }

        var photo = await AppServices.Camera.TakePhotoAsync();

        if (photo == null)
        {
            Text = "Cancelado";
            PhotoPath = null;
            return;
        }

        Text = photo;
        PhotoPath = photo;
    }


    [RelayCommand]
    public async Task Record()
    {
        try
        {
            if (!await AppServices.MicrophonePermission.EnsurePermissionAsync())
            {
                Text = "Permiso denegado";
                return;
            }

            AppServices.AudioPlayer
                .PlayFromAsset("avares://InteractiveApp/Assets/record.mp3");

            Text = "Preparando…";
            IsRecord = true;
            var audio = await AppServices.AudioRecorder.RecordAsync(3);

            Text = "Escuchando…";

            //Text = await AppServices.WhisperService.TranscribeAudioAsync(audio);
            Text = await AppServices.SttService.TranscribeAsync(audio);

            AppServices.AudioPlayer
                .PlayFromAsset("avares://InteractiveApp/Assets/endrecord.mp3");
            IsRecord = false;
        }
        catch (Exception ex)
        {
            Text = "ERROR: " + ex.GetType().Name;
            Console.WriteLine(ex);
        }
    }
}