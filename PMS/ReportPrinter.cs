using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PMS
{
    internal static class ReportPrinter
    {
        public static void PreviewTable(IWin32Window owner, string title, string subtitle, DataTable table, string totalColumn = null)
        {
            if (table == null || table.Rows.Count == 0)
            {
                MessageBox.Show(owner, "There is nothing to print yet.", "No printable data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = 0;
            using (PrintDocument document = new PrintDocument())
            {
                document.DocumentName = title;
                document.DefaultPageSettings.Margins = new Margins(48, 48, 48, 48);
                document.PrintPage += delegate(object sender, PrintPageEventArgs e)
                {
                    Graphics g = e.Graphics;
                    Rectangle bounds = e.MarginBounds;
                    int y = bounds.Top;
                    using (Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold))
                    using (Font subFont = new Font("Segoe UI", 9, FontStyle.Regular))
                    using (Font headFont = new Font("Segoe UI", 9, FontStyle.Bold))
                    using (Font rowFont = new Font("Segoe UI", 9, FontStyle.Regular))
                    using (Font footFont = new Font("Segoe UI", 10, FontStyle.Bold))
                    using (Brush ink = new SolidBrush(Color.FromArgb(22, 45, 62)))
                    using (Brush muted = new SolidBrush(Color.FromArgb(90, 104, 116)))
                    using (Brush accent = new SolidBrush(Color.FromArgb(0, 138, 128)))
                    using (Pen rule = new Pen(Color.FromArgb(205, 218, 224)))
                    using (StringFormat cellFormat = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                    {
                        g.DrawString("SINDROM", titleFont, ink, bounds.Left, y);
                        y += 32;
                        g.DrawString(title, headFont, accent, bounds.Left, y);
                        y += 22;
                        if (!String.IsNullOrWhiteSpace(subtitle))
                        {
                            g.DrawString(subtitle, subFont, muted, bounds.Left, y);
                            y += 22;
                        }
                        g.DrawLine(rule, bounds.Left, y, bounds.Right, y);
                        y += 12;

                        int columns = Math.Max(1, table.Columns.Count);
                        float columnWidth = bounds.Width / (float)columns;
                        for (int c = 0; c < columns; c++)
                        {
                            RectangleF cell = new RectangleF(bounds.Left + c * columnWidth + 4, y, columnWidth - 8, 22);
                            g.DrawString(table.Columns[c].ColumnName, headFont, ink, cell, cellFormat);
                        }
                        y += 26;
                        g.DrawLine(rule, bounds.Left, y, bounds.Right, y);
                        y += 8;

                        while (rowIndex < table.Rows.Count && y + 24 < bounds.Bottom - 44)
                        {
                            for (int c = 0; c < columns; c++)
                            {
                                object value = table.Rows[rowIndex][c];
                                string text = value == null || value == DBNull.Value ? "" : Convert.ToString(value);
                                if (value is decimal || value is double || value is float)
                                    text = Convert.ToDecimal(value).ToString("N2");
                                RectangleF cell = new RectangleF(bounds.Left + c * columnWidth + 4, y, columnWidth - 8, 20);
                                g.DrawString(text, rowFont, muted, cell, cellFormat);
                            }
                            y += 24;
                            rowIndex++;
                        }

                        if (rowIndex < table.Rows.Count)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        if (!String.IsNullOrWhiteSpace(totalColumn) && table.Columns.Contains(totalColumn))
                        {
                            decimal total = 0;
                            foreach (DataRow row in table.Rows)
                                if (row[totalColumn] != DBNull.Value)
                                    total += Convert.ToDecimal(row[totalColumn]);
                            y += 6;
                            g.DrawLine(rule, bounds.Left, y, bounds.Right, y);
                            y += 12;
                            g.DrawString("Total: " + total.ToString("N2") + " BDT", footFont, ink, bounds.Left, y);
                        }
                        g.DrawString("Printed " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), subFont, muted, bounds.Left, bounds.Bottom - 16);
                    }
                    e.HasMorePages = false;
                };

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.Width = 1000;
                    preview.Height = 760;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.ShowDialog(owner);
                }
            }
        }
    }
}
