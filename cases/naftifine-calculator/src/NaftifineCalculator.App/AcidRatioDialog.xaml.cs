using System.Windows;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

/// <summary>
/// Asks for the Acid ratio. Saving goes through <c>trySave</c>, which refuses text that is not a
/// positive number. When <c>offerManualShare</c> is set, the user may instead choose «задать долю вручную».
/// </summary>
public partial class AcidRatioDialog : Window
{
    private readonly Func<string, bool> _trySave;

    public AcidRatioDialog(string ratioText, bool offerManualShare, Func<string, bool> trySave)
    {
        InitializeComponent();
        _trySave = trySave;
        Prompt.Text = offerManualShare
            ? $"Для «{InitialCatalog.Chitosan}» не задано соотношение кислоты: сколько граммов " +
              $"«{InitialCatalog.HydrochloricAcid5}» нужно на 1 г хитозана. Оно сохранится в справочник. " +
              "Если соотношение пока неизвестно, задайте долю кислоты вручную для этого расчёта."
            : $"Сколько граммов «{InitialCatalog.HydrochloricAcid5}» нужно на 1 г «{InitialCatalog.Chitosan}». " +
              "Новое значение сохранится в справочник.";
        ManualShareButton.Visibility = offerManualShare ? Visibility.Visible : Visibility.Collapsed;
        RatioBox.Text = ratioText;
        Loaded += (_, _) =>
        {
            RatioBox.Focus();
            RatioBox.SelectAll();
        };
    }

    /// <summary>True when the user chose «задать долю вручную» instead of a ratio.</summary>
    public bool ManualShareChosen { get; private set; }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        if (!_trySave(RatioBox.Text))
        {
            ErrorText.Visibility = Visibility.Visible;
            RatioBox.Focus();
            RatioBox.SelectAll();
            return;
        }

        DialogResult = true;
    }

    private void OnManualShare(object sender, RoutedEventArgs e)
    {
        ManualShareChosen = true;
        DialogResult = true;
    }
}
