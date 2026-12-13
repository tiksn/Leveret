using LanguageExt;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Primitives.Extensions;
using System;
using TIKSN.Concurrency;
using TIKSN.Leveret.Interpretation.Abstractions;
using TIKSN.UI.Events;
using TIKSN.UI.ViewModels;

namespace TIKSN.Leveret.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly ObservableAsPropertyHelper<InterpretationResult> _executionResults;
    private string _inputSourceCode = string.Empty;

    public MainWindowViewModel(
        IInterpretationService interpretationService,
        ISequencers sequencers,
        IReactiveEventAggregator eventAggregator,
        IScreen hostScreen) : base(sequencers, eventAggregator, hostScreen, ["main"])
    {
        if (interpretationService == null)
        {
            throw new ArgumentNullException(nameof(interpretationService));
        }

        _executionResults = this
        .WhenAnyValue(x => x.InputSourceCode)
        .Throttle(TimeSpan.FromMilliseconds(800))
        .DistinctUntilChanged()
        .Where(code => !string.IsNullOrWhiteSpace(code))
        .SelectAsync(interpretationService.InterpretationAsync)
        .ObserveOn(sequencers.MainThreadSequencer)
        .ToProperty(this, x => x.ExecutionResults);
    }

    public InterpretationResult ExecutionResults => _executionResults.Value;

    public string InputSourceCode
    {
        get => _inputSourceCode;
        set => this.RaiseAndSetIfChanged(ref _inputSourceCode, value);
    }
}