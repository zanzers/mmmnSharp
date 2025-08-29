using System;
using System.IO;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;


namespace WriteExcel
{
    public static class FeatureExcelWriter
    {
        private static readonly string filePath = "features.xlsx";
        private static bool isFirstWrite = true;

        public static void AppendFeatures(Dictionary<string, object> features)
        {
       
            if (isFirstWrite || !File.Exists(filePath))
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
                    Console.WriteLine("Creating new Excel file.");

                using (SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    SheetData sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                    Sheet sheet = new Sheet()
                    {
                        Id = workbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Features"
                    };
                    sheets.Append(sheet);

                   
                    Row headerRow = new Row();
                    foreach (var key in features.Keys)
                        headerRow.Append(CreateCell(key));
                    sheetData.Append(headerRow);

                
                    Row dataRow = new Row();
                    foreach (var val in features.Values)
                        dataRow.Append(CreateCell(val?.ToString() ?? ""));
                    sheetData.Append(dataRow);

                    workbookPart.Workbook.Save();
                }

                isFirstWrite = false;
            }
            else
            {
                using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, true))
                {
                    var worksheetPart = (WorksheetPart)document.WorkbookPart!
                        .GetPartById(document.WorkbookPart.Workbook.Sheets!.GetFirstChild<Sheet>()!.Id!);
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>()!;

                  
                    Row newRow = new Row();
                    foreach (var val in features.Values)
                        newRow.Append(CreateCell(val?.ToString() ?? ""));
                    sheetData.Append(newRow);

                    worksheetPart.Worksheet.Save();
                }
            }
        }

        private static Cell CreateCell(string text)
        {
            return new Cell()
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text)
            };
        }
    }
}



