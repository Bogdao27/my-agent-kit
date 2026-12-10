using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using NaftifineCalculator.Core;

namespace NaftifineCalculator.App;

/// <summary>Lays out a <see cref="PrintedWeighingSheet"/> on paper as a <see cref="FlowDocument"/> (ADR-0003).</summary>
public static class WeighingSheetDocument
{
    private const double FontSize = 14;

    /// <summary>The index of the «Навеска, г» column, the last of «№ · Компонент · Доля, % · Навеска, г».</summary>
    private const int WeighedAmountColumn = 3;

    /// <summary>Page margin: 72 units = 0.75 in ≈ 19 mm.</summary>
    private const double PageMargin = 72;
    private static readonly Thickness CellPadding = new(6, 3, 6, 3);
    private static readonly Brush LineBrush = Brushes.Black;
    private static readonly Brush NoteBrush = Brushes.DimGray;

    /// <param name="pageWidth">Paper width in device-independent units (1/96 in).</param>
    /// <param name="pageHeight">Paper height in device-independent units.</param>
    public static FlowDocument Build(PrintedWeighingSheet sheet, double pageWidth, double pageHeight)
    {
        var contentWidth = pageWidth - 2 * PageMargin;
        var document = new FlowDocument
        {
            PageWidth = pageWidth,
            PageHeight = pageHeight,
            PagePadding = new Thickness(PageMargin),
            // One column across the page: FlowDocument otherwise splits wide pages into columns.
            ColumnWidth = contentWidth,
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = FontSize,
            Language = System.Windows.Markup.XmlLanguage.GetLanguage("ru-RU"),
        };

        document.Blocks.Add(new Paragraph(new Run(sheet.Title))
        {
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 12),
        });

        foreach (var line in sheet.Header)
        {
            document.Blocks.Add(new Paragraph(new Run(line)) { Margin = new Thickness(0, 0, 0, 4) });
        }

        document.Blocks.Add(Table(sheet, contentWidth));
        return document;
    }

    private static Table Table(PrintedWeighingSheet sheet, double width)
    {
        // Fixed widths: a star-sized column collapses when the table is paginated for printing.
        const double numberWidth = 40, shareWidth = 170, amountWidth = 110;
        var nameWidth = Math.Max(120, width - numberWidth - shareWidth - amountWidth);
        var table = new Table
        {
            CellSpacing = 0,
            BorderBrush = LineBrush,
            BorderThickness = new Thickness(0.5),
            Margin = new Thickness(0, 12, 0, 0),
        };
        table.Columns.Add(new TableColumn { Width = new GridLength(numberWidth) });
        table.Columns.Add(new TableColumn { Width = new GridLength(nameWidth) });
        table.Columns.Add(new TableColumn { Width = new GridLength(shareWidth) });
        table.Columns.Add(new TableColumn { Width = new GridLength(amountWidth) });

        var header = new TableRowGroup();
        var headerRow = new TableRow { FontWeight = FontWeights.SemiBold };
        for (var column = 0; column < sheet.ColumnHeaders.Count; column++)
        {
            headerRow.Cells.Add(Cell(new Paragraph(new Run(sheet.ColumnHeaders[column])), column));
        }

        header.Rows.Add(headerRow);
        table.RowGroups.Add(header);

        var body = new TableRowGroup();
        foreach (var line in sheet.Lines)
        {
            body.Rows.Add(Row(line));
        }

        table.RowGroups.Add(body);
        return table;
    }

    private static TableRow Row(PrintedLine line)
    {
        var row = new TableRow();
        var name = new Paragraph(new Run(line.Name));
        switch (line.Kind)
        {
            case PrintedLineKind.Breakdown:
                name.TextIndent = 20;
                row.Foreground = NoteBrush;
                break;
            case PrintedLineKind.Total:
                name.TextAlignment = TextAlignment.Right;
                row.FontWeight = FontWeights.SemiBold;
                break;
        }

        var share = new Paragraph(new Run(line.Share));
        if (line.ShareReason.Length > 0)
        {
            share.Inlines.Add(new Run("  " + line.ShareReason) { FontStyle = FontStyles.Italic, Foreground = NoteBrush });
        }

        row.Cells.Add(Cell(new Paragraph(new Run(line.Number)), 0));
        row.Cells.Add(Cell(name, 1));
        row.Cells.Add(Cell(share, 2));
        row.Cells.Add(Cell(new Paragraph(new Run(line.WeighedAmount)), WeighedAmountColumn));
        return row;
    }

    /// <summary>A bordered cell; the Weighed amount column is right-aligned so the decimal commas line up.</summary>
    private static TableCell Cell(Paragraph content, int column)
    {
        if (column == WeighedAmountColumn)
        {
            content.TextAlignment = TextAlignment.Right;
        }

        content.Margin = new Thickness(0);
        return new TableCell(content)
        {
            BorderBrush = LineBrush,
            BorderThickness = new Thickness(0.5),
            Padding = CellPadding,
        };
    }
}
