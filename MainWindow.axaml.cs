using System.Reactive;
using System.Reactive.Linq;
using Avalonia.Controls;
using ReactiveUI;

namespace RxCommandTest;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        CrashButton.Command = ReactiveCommand.CreateFromObservable(
            () => Observable.Return(Unit.Default)
                .ObserveOn(RxApp.MainThreadScheduler)
                .SubscribeOn(RxApp.MainThreadScheduler),
            Observable.Return(true)
                .ObserveOn(RxApp.MainThreadScheduler)
                .SubscribeOn(RxApp.MainThreadScheduler));
    }
}