using System.Drawing;
using System.Windows.Forms;
using BdoClient.Update;

namespace BdoClient;

internal sealed class LauncherUpdateRequiredDialog : Form
{
    private readonly Button _cancelButton;
    private readonly Button _updateButton;

    private LauncherUpdateRequiredDialog(UpdateCandidate candidate)
    {
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9.5F);
        Text = "Оновіть лаунчер";
        AccessibleName = Text;
        BackColor = UiTheme.Background;
        ForeColor = UiTheme.PrimaryText;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        AutoScroll = true;
        Padding = new Padding(UiTheme.Scale(this, 24));

        var content = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            Width = UiTheme.Scale(this, 460),
            BackColor = UiTheme.Background
        };

        content.Controls.Add(new Panel
        {
            Height = UiTheme.Scale(this, 3),
            Dock = DockStyle.Top,
            BackColor = UiTheme.Accent,
            Margin = new Padding(0, 0, 0, UiTheme.Scale(this, 16))
        });

        var heading = CreateLabel("Оновіть лаунчер", 15F, FontStyle.Bold, UiTheme.PrimaryText);
        heading.AccessibleName = "Оновіть лаунчер";
        heading.Margin = new Padding(0, 0, 0, UiTheme.Scale(this, 12));
        content.Controls.Add(heading);

        var supportingText = CreateLabel(
            $"Щоб продовжити роботу з локалізацією, спочатку оновіть лаунчер до {candidate.TagName}.\n\n" +
            "Оновлення лаунчера містять виправлення, потрібні для правильного встановлення та оновлення локалізацій.",
            9.5F, FontStyle.Regular, UiTheme.SecondaryText);
        supportingText.Margin = new Padding(0, UiTheme.Scale(this, 6), 0, UiTheme.Scale(this, 18));
        content.Controls.Add(supportingText);

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Dock = DockStyle.Top,
            BackColor = UiTheme.Background,
            Margin = new Padding(0)
        };

        _updateButton = new Button
        {
            Text = $"Оновити до {candidate.TagName}",
            AutoSize = true,
            MinimumSize = new Size(UiTheme.Scale(this, 140), UiTheme.Scale(this, 38)),
            Margin = new Padding(UiTheme.Scale(this, 10), 0, 0, 0),
            DialogResult = DialogResult.None
        };
        UiTheme.StylePrimaryButton(_updateButton);
        _updateButton.Click += (_, _) => DialogResult = DialogResult.Yes;

        _cancelButton = new Button
        {
            Text = "Скасувати",
            AutoSize = true,
            MinimumSize = new Size(UiTheme.Scale(this, 100), UiTheme.Scale(this, 38)),
            Margin = new Padding(0),
            DialogResult = DialogResult.Cancel
        };
        UiTheme.StyleSecondaryButton(_cancelButton);
        buttons.Controls.Add(_updateButton);
        buttons.Controls.Add(_cancelButton);
        content.Controls.Add(buttons);

        Controls.Add(content);
        CancelButton = _cancelButton;
        Shown += (_, _) => _cancelButton.Focus();
        Load += (_, _) => ClampToWorkingArea();
    }

    internal static bool Show(IWin32Window owner, UpdateCandidate candidate)
    {
        using var dialog = new LauncherUpdateRequiredDialog(candidate);
        return dialog.ShowDialog(owner) == DialogResult.Yes;
    }

    private Label CreateLabel(string text, float fontSize, FontStyle fontStyle, Color color) => new()
    {
        AutoSize = true,
        MaximumSize = new Size(UiTheme.Scale(this, 460), 0),
        Text = text,
        Font = new Font(Font.FontFamily, fontSize, fontStyle),
        ForeColor = color,
        BackColor = UiTheme.Background,
        AccessibleName = text,
        Margin = new Padding(0)
    };

    private void ClampToWorkingArea()
    {
        var workingArea = Screen.FromControl(this).WorkingArea;
        var maximumHeight = Math.Max(UiTheme.Scale(this, 320), workingArea.Height - UiTheme.Scale(this, 48));
        if (Height > maximumHeight)
        {
            Height = maximumHeight;
            AutoScroll = true;
        }
    }
}
