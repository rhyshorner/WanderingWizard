using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace WanderingWizard.Android;

[Activity(Label = "The Wandering Wizard", Theme = "@style/WizardTheme", Icon = "@drawable/wizard", MainLauncher = true,
    Exported = true, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode,
    WindowSoftInputMode = global::Android.Views.SoftInput.AdjustResize | global::Android.Views.SoftInput.StateHidden)]
public class MainActivity : AvaloniaMainActivity
{
    protected override async void OnStop()
    {
        base.OnStop();
        if (Avalonia.Application.Current is App.App app) await app.SuspendAsync();
    }
}
