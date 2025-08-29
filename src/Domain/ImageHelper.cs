using System;
using System.IO;
using System.Linq;
using OpenCvSharp;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Helper
{
    public static class Helpers
    {
        public static (Mat color, Mat gray) ConvertImgColor(string ImagePath)
        {
            if (string.IsNullOrEmpty(ImagePath))
            {
                throw new InvalidOperationException("Image path not set.");
            }

            Mat imgColor = Cv2.ImRead(ImagePath, ImreadModes.Color);
            Mat imgGray = Cv2.ImRead(ImagePath, ImreadModes.Grayscale);

            if (imgColor.Empty() || imgGray.Empty())
            {
                throw new Exception("Failed to load Image.");
            }

            return (imgColor, imgGray);
        }

    }

    public static class FeatureExcelWriter
    {
        private static string filePath = "features.xlsx";


        public static void WriteFeatures(List<Dictionary<string, object>> allFeatures)
        {
            // if (File.Exists(filePath))
            //     File.Delete(filePath);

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

                var headers = allFeatures.SelectMany(f => f.Keys).Distinct().ToList();

                Row headerRow = new Row();
                foreach (var header in headers)
                    headerRow.Append(CreateCell(header));
                sheetData.Append(headerRow);

                foreach (var features in allFeatures)
                {
                    Row newRow = new Row();
                    foreach (var header in headers)
                    {
                        if (features.ContainsKey(header))
                            newRow.Append(CreateCell(features[header]?.ToString() ?? ""));
                        else
                            newRow.Append(CreateCell(""));

                    }
                    sheetData.Append(newRow);
                }

                worksheetPart.Worksheet.Save();
                workbookPart.Workbook.Save();

                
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







