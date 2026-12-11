using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace VLAP;

/// <summary>
/// Opened while a file is added: tick the categories the new entry starts with.
/// Confirming without a tick is allowed and means "no category", the entry shows under «Все».
/// </summary>
public partial class AddCategoriesWindow : Window
{
    private readonly List<CategoryPick> _picks = new();

    /// <summary>Ticked keys after confirm; null while the dialog is cancelled.</summary>
    public List<string>? Result { get; private set; }

    /// <param name="preselected">Keys already ticked when the dialog opens, usually the category it was dropped on.</param>
    public AddCategoriesWindow(IReadOnlyList<AppCategory> categories, string appName, IEnumerable<string>? preselected)
    {
        InitializeComponent();

        TitleText.Text = appName;

        var keys = preselected?.ToList() ?? new List<string>();
        foreach (var category in categories)
            _picks.Add(new CategoryPick
            {
                Key = category.Key,
                Label = category.Label,
                IsOn = keys.Contains(category.Key, StringComparer.OrdinalIgnoreCase)
            });
        CategoryChips.ItemsSource = _picks;

        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) DialogResult = false;
        };
    }

    private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Result = _picks.Where(p => p.IsOn).Select(p => p.Key).ToList();
        DialogResult = true;
    }
}
