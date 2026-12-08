using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PMS
{
    public class ModernForm : Form
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.CenterScreen;

            ModernTheme.Apply(this);
            FitToWorkArea();
        }

        private void FitToWorkArea()
        {
            if (ClientSize.Width < 1 || ClientSize.Height < 1)
                return;

            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            float maxWidth = Math.Max(320, workArea.Width - 40);
            float maxHeight = Math.Max(240, workArea.Height - 72);
            Size contentSize = GetContentSize();
            float scale = Math.Min(1f, Math.Min(maxWidth / contentSize.Width, maxHeight / contentSize.Height));
            if (scale >= 0.999f)
                return;

            SuspendLayout();
            ScaleControls(Controls, scale);
            if (WindowState == FormWindowState.Normal)
            {
                ClientSize = new Size(Math.Max(320, (int)Math.Round(contentSize.Width * scale)),
                                      Math.Max(240, (int)Math.Round(contentSize.Height * scale)));
            }
            ResumeLayout(true);
        }

        private Size GetContentSize()
        {
            int width = ClientSize.Width;
            int height = ClientSize.Height;
            foreach (Control control in Controls)
            {
                width = Math.Max(width, control.Right);
                height = Math.Max(height, control.Bottom);
            }
            return new Size(Math.Max(1, width), Math.Max(1, height));
        }

        private static void ScaleControls(Control.ControlCollection controls, float scale)
        {
            foreach (Control control in controls)
            {
                Font oldFont = control.Font;
                float fontSize = Math.Max(8f, oldFont.Size * scale);
                control.Font = new Font(oldFont.FontFamily, fontSize, oldFont.Style, GraphicsUnit.Point, oldFont.GdiCharSet, oldFont.GdiVerticalFont);
                control.Margin = ScalePadding(control.Margin, scale);
                control.Padding = ScalePadding(control.Padding, scale);

                if (control is DataGridView)
                {
                    DataGridView grid = (DataGridView)control;
                    grid.RowTemplate.Height = Math.Max(20, (int)Math.Round(grid.RowTemplate.Height * scale));
                    grid.ColumnHeadersHeight = Math.Max(24, (int)Math.Round(grid.ColumnHeadersHeight * scale));
                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        if (column.Width > 0)
                            column.Width = Math.Max(35, (int)Math.Round(column.Width * scale));
                    }
                }

                Rectangle bounds = control.Bounds;
                control.SetBounds((int)Math.Round(bounds.X * scale),
                                  (int)Math.Round(bounds.Y * scale),
                                  Math.Max(1, (int)Math.Round(bounds.Width * scale)),
                                  Math.Max(1, (int)Math.Round(bounds.Height * scale)));

                if (control.Controls.Count > 0)
                    ScaleControls(control.Controls, scale);
            }
        }

        private static Padding ScalePadding(Padding padding, float scale)
        {
            return new Padding((int)Math.Round(padding.Left * scale),
                               (int)Math.Round(padding.Top * scale),
                               (int)Math.Round(padding.Right * scale),
                               (int)Math.Round(padding.Bottom * scale));
        }
    }

    internal static class ModernTheme
    {
        public static readonly Color Canvas = Color.FromArgb(226, 230, 234);
        public static readonly Color Surface = Color.FromArgb(237, 240, 243);
        public static readonly Color Input = Color.White;
        public static readonly Color Ink = Color.FromArgb(25, 42, 62);
        public static readonly Color Muted = Color.FromArgb(97, 115, 134);
        public static readonly Color Primary = Color.FromArgb(8, 117, 168);
        public static readonly Color PrimaryHover = Color.FromArgb(6, 91, 133);
        public static readonly Color Header = Color.FromArgb(18, 37, 58);
        public static readonly Color HeaderText = Color.FromArgb(241, 248, 250);
        public static readonly Color Border = Color.FromArgb(214, 220, 226);
        public static readonly Color Danger = Color.FromArgb(185, 55, 63);

        public static void Apply(Form form)
        {
            form.BackColor = Canvas;
            form.ForeColor = Ink;
            form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
            StyleChildren(form, form.Controls, false);
        }

        private static void StyleChildren(Form form, Control.ControlCollection controls, bool darkSurface)
        {
            foreach (Control control in controls)
            {
                bool childDarkSurface = darkSurface;
                if (control is Panel)
                {
                    Panel panel = (Panel)control;
                    bool isHeader = control.Parent == form && panel.Top <= 24 && panel.Height <= 125 && panel.Width >= form.ClientSize.Width * 0.70;
                    childDarkSurface = isHeader;
                    if (panel.BackgroundImage == null)
                        panel.BackColor = isHeader ? Header : Surface;
                }
                else if (control is GroupBox)
                {
                    control.BackColor = Surface;
                }

                StyleControl(form, control, darkSurface);
                if (control.Controls.Count > 0)
                    StyleChildren(form, control.Controls, childDarkSurface);
            }
        }

        private static void StyleControl(Form form, Control control, bool darkSurface)
        {
            FontStyle fontStyle = control.Font.Style;
            float fontSize = control.Font.Size;
            FontFamily fontFamily = new FontFamily("Segoe UI");
            if (control is LinkLabel)
            {
                control.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 15f)), fontStyle, GraphicsUnit.Point);
                control.ForeColor = Primary;
                ((LinkLabel)control).LinkColor = Primary;
                ((LinkLabel)control).ActiveLinkColor = PrimaryHover;
            }
            else if (control is Label)
            {
                Label label = (Label)control;
                bool heading = fontSize >= 18f || fontStyle == FontStyle.Bold;
                control.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 24f)), heading ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                control.ForeColor = darkSurface ? HeaderText : (heading ? Ink : Muted);
                if (label.Cursor == Cursors.Hand)
                {
                    label.MouseEnter += delegate { label.ForeColor = Primary; };
                    label.MouseLeave += delegate { label.ForeColor = darkSurface ? HeaderText : Muted; };
                }
            }
            else if (control is Button)
            {
                Button button = (Button)control;
                string text = button.Text.Trim();
                bool isDanger = ContainsAny(text, "delete", "remove", "cancel order");
                bool isPrimary = ContainsAny(text, "log in", "login", "sign up", "submit", "save", "add", "search", "place order", "make payment", "update", "confirm", "send", "proceed", "checkout", "request");
                button.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 14f)), fontStyle == FontStyle.Regular ? FontStyle.Bold : fontStyle, GraphicsUnit.Point);
                button.Margin = new Padding(6);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = isPrimary || isDanger ? 0 : 1;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = isDanger ? Color.FromArgb(255, 238, 239) : (isPrimary ? PrimaryHover : Color.FromArgb(235, 242, 246));
                button.BackColor = isDanger ? Color.FromArgb(255, 242, 243) : (isPrimary ? Primary : Surface);
                button.ForeColor = isDanger ? Danger : (isPrimary ? Color.White : Ink);
                button.UseVisualStyleBackColor = false;
                button.Cursor = Cursors.Hand;
                button.Resize += delegate { RoundButton(button); };
                RoundButton(button);
            }
            else if (control is TextBoxBase)
            {
                control.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 14f)), FontStyle.Regular, GraphicsUnit.Point);
                control.BackColor = Input;
                control.ForeColor = Ink;
            }
            else if (control is ComboBox)
            {
                control.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 14f)), FontStyle.Regular, GraphicsUnit.Point);
                control.BackColor = Input;
                control.ForeColor = Ink;
                ((ComboBox)control).FlatStyle = FlatStyle.Flat;
            }
            else if (control is DataGridView)
            {
                DataGridView grid = (DataGridView)control;
                grid.BackgroundColor = Surface;
                grid.BorderStyle = BorderStyle.None;
                grid.GridColor = Border;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Header;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font(fontFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point);
                grid.DefaultCellStyle.BackColor = Surface;
                grid.DefaultCellStyle.ForeColor = Ink;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 238, 248);
                grid.DefaultCellStyle.SelectionForeColor = Ink;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251);
                grid.RowHeadersVisible = false;
            }
            else if (control is CheckBox || control is RadioButton || control is DateTimePicker)
            {
                control.Font = new Font(fontFamily, Math.Max(9f, Math.Min(fontSize, 14f)), FontStyle.Regular, GraphicsUnit.Point);
                control.ForeColor = darkSurface ? HeaderText : Ink;
                if (control is DateTimePicker)
                    control.BackColor = Input;
            }
            else if (control is Panel || control is GroupBox || control is TabPage)
            {
                control.ForeColor = darkSurface ? HeaderText : Ink;
            }

            if (control.Cursor == Cursors.Hand && !(control is Button))
                control.Cursor = Cursors.Hand;
        }

        private static bool ContainsAny(string text, params string[] values)
        {
            foreach (string value in values)
            {
                if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static void RoundButton(Button button)
        {
            if (button.Width < 8 || button.Height < 8)
                return;

            int radius = Math.Min(10, button.Height / 3);
            Rectangle bounds = new Rectangle(0, 0, button.Width, button.Height);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(bounds.Left, bounds.Top, radius * 2, radius * 2, 180, 90);
                path.AddArc(bounds.Right - radius * 2, bounds.Top, radius * 2, radius * 2, 270, 90);
                path.AddArc(bounds.Right - radius * 2, bounds.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();
                Region previousRegion = button.Region;
                button.Region = new Region(path);
                if (previousRegion != null)
                    previousRegion.Dispose();
            }
        }
    }
}
