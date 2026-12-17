//using NPOI.HSSF.UserModel;
//using NPOI.SS.UserModel;
//using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.CPK
{
    /// <summary>
    /// CPK计算
    /// </summary>
    public class CPKCalculation
    {
        #region 属性
        //基础参数  --公司等
        //轴1
        //轴2
        //mark1 坐标
        //mark1 样式
        //mark2 坐标
        //mark2 样式
        //循环次数
        #endregion
        #region 方法
        //初始化当前类 下放所需参数
        //cpk 计算方法
        //mark 点查找及坐标反馈  
        //保存数据
        // .....
        #endregion


        public static string[] Rows1 = new string[] { "智茂科技有限公司\r\n精度检验纪录表" };
        public static string[] Rows2 = new string[] { "设备编号", "", "", "", "设备名称", "", "", "" };
        public static string[] Rows3 = new string[] { "检验项目", "", "", "", "评估标准", "", "", "" };
        public static string[] Rows4 = new string[] { "测试区域", "", "", "", "使用部门", "", "", "" };
        public static string[] Rows5 = new string[] { "测定时间", "", "", "", "测定类别", "", "■ 入厂  □ 普查  □ 维修", "" };
        public static string[] Rows6 = new string[] { "特性名称", "", "對位兩點軸間距", "" };
        public static string[] Rows7 = new string[] { "在稳定状态下连续测量50个数值", "" };
        public static string[] Rows8 = new string[] { "项目", "", "X_Distance", "", "", "Y_Distance" };
        public static string[] Rows9 = new string[] { "标准值", "", "", "", "", "" };
        public static string[] Rows10 = new string[] { "上规格", "", "", "", "", "" };
        public static string[] Rows11 = new string[] { "下规格", "", "", "", "", "" };
        public static string[] Rows12 = new string[] { "Max", "", "", "", "", "" };
        public static string[] Rows13 = new string[] { "Min", "", "", "", "", "" };
        public static string[] Rows14 = new string[] { "CL", "", "", "", "", "" };
        public static string[] Rows15 = new string[] { "σ", "", "", "", "", "" };
        public static string[] Rows16 = new string[] { "UCL", "", "", "", "", "" };
        public static string[] Rows17 = new string[] { "LCL", "", "", "", "", "" };
        public static string[] Rows18 = new string[] { "CPU", "", "", "", "", "" };
        public static string[] Rows19 = new string[] { "CPL", "", "", "", "", "" };
        public static string[] Rows20 = new string[] { "CP", "", "", "", "", "" };
        public static string[] Rows21 = new string[] { "CPK", "", "", "", "", "" };
        public static string[] Rows22 = new string[] { "结论", "", "", "" };
        public static string[] Rows23 = new string[] { "说明：", "1、对σ machine进行估计；", "" };
        public static string[] Rows24 = new string[] { "", "2、CPK是CPU和CPL中的较小者，CPK必须至少为1.67，特殊情况下，也不能低于1.33；", "" };
        public static string[] Rows25 = new string[] { "", "3、取样时，必须确保已排除了人员、环境、加工方法与材料的影响，且取样数必须大于50。", "" };
        public static string[] Rows26 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows27 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows28 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows29 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows30 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows31 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows32 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows33 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows34 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows35 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows36 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows37 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows38 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows39 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows40 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows41 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows42 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows43 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows44 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows45 = new string[] { "", "", "", "", "", "", "", "", };
        public static string[] Rows46 = new string[] { "批准", "", "", "", "测定人员", "", "", "" };
        public static string[] Rows47 = new string[] { "编号", "", "X_Distance", "", "", "Y_Distance" };
        public static string[] Rows10000 = new string[] { "", "", "", "", "", "", "", "", };
        public static List<string[]> DataStrings = new List<string[]>();
        public CPKCalculation(int number)
        {

            if (DataStrings.Count>0)
            {
                DataStrings.Clear();
            }
            DataStrings.Add(Rows1);
            DataStrings.Add(Rows2);
            DataStrings.Add(Rows3);
            DataStrings.Add(Rows4);
            DataStrings.Add(Rows5);
            DataStrings.Add(Rows6);
            DataStrings.Add(Rows7);
            DataStrings.Add(Rows8);
            DataStrings.Add(Rows9);
            DataStrings.Add(Rows10);
            DataStrings.Add(Rows11);
            DataStrings.Add(Rows12);
            DataStrings.Add(Rows13);
            DataStrings.Add(Rows14);
            DataStrings.Add(Rows15);
            DataStrings.Add(Rows16);
            DataStrings.Add(Rows17);
            DataStrings.Add(Rows18);
            DataStrings.Add(Rows19);
            DataStrings.Add(Rows20);
            DataStrings.Add(Rows21);
            DataStrings.Add(Rows22);
            DataStrings.Add(Rows23);
            DataStrings.Add(Rows24);
            DataStrings.Add(Rows25);
            DataStrings.Add(Rows26);
            DataStrings.Add(Rows27);
            DataStrings.Add(Rows28);
            DataStrings.Add(Rows29);
            DataStrings.Add(Rows30);
            DataStrings.Add(Rows31);
            DataStrings.Add(Rows32);
            DataStrings.Add(Rows33);
            DataStrings.Add(Rows34);
            DataStrings.Add(Rows35);
            DataStrings.Add(Rows36);
            DataStrings.Add(Rows37);
            DataStrings.Add(Rows38);
            DataStrings.Add(Rows39);
            DataStrings.Add(Rows40);
            DataStrings.Add(Rows41);
            DataStrings.Add(Rows42);
            DataStrings.Add(Rows43);
            DataStrings.Add(Rows44);
            DataStrings.Add(Rows45);
            DataStrings.Add(Rows46);
            DataStrings.Add(Rows47);

            for (int i = 0; i < number; i++)
            {
                DataStrings.Add(Rows10000);
            }


        }

 //       public static void CreateExcelWithMergedCells(string filePath, int number)
 //       {
 //           IWorkbook workbook;
 //           if (filePath.EndsWith(".xlsx"))
 //               workbook = new XSSFWorkbook();
 //           else
 //               workbook = new HSSFWorkbook();

 //           ISheet sheet = workbook.CreateSheet("示例表");

 //           ICellStyle headerStyle = CreateCellStyle(workbook, true, 16, HorizontalAlignment.Center, VerticalAlignment.Center, FillPattern.SolidForeground, IndexedColors.LightBlue.Index);
 //           ICellStyle mergedCellStyle = CreateCellStyle(workbook, false, 12, HorizontalAlignment.Center, VerticalAlignment.Center, FillPattern.NoFill, IndexedColors.White.Index);
 //           ICellStyle normalCellStyle = CreateCellStyle(workbook, false, 12, HorizontalAlignment.Left, VerticalAlignment.Center, FillPattern.NoFill, IndexedColors.White.Index);
 //           sheet.SetColumnWidth(0, 10 * 256);  
 //           sheet.SetColumnWidth(1, 10 * 256);  
 //           sheet.SetColumnWidth(2, 20 * 256);  
 //           sheet.SetColumnWidth(3, 20 * 256);  
 //           sheet.SetColumnWidth(4, 10 * 256);  
 //           sheet.SetColumnWidth(5, 10 * 256);  
 //           sheet.SetColumnWidth(6, 20 * 256);  
 //           sheet.SetColumnWidth(7, 20 * 256);  


 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 7));
 //           IRow row1 = sheet.CreateRow(0);
 //           row1.HeightInPoints = 40;
 //           ICell cell1 = row1.CreateCell(0);
 //           cell1.SetCellValue("智茂科技有限公司\r\n精度检验纪录表");
 //           cell1.CellStyle = headerStyle;




 //           int firstRow = 0; int lastRow = 0; int firstCol = 0; int lastCol = 0;
 //           int CouAdd = 0;
 //           IRow row3; ICell cell3;
 //           for (int i = 1; i < 5; i++)
 //           {
 //               firstRow = i;
 //               lastRow = i;
 //               CouAdd = 0;
 //               for (int j = 0; j < 4; j++)
 //               {

 //                   firstCol = CouAdd + j;
 //                   lastCol = CouAdd + j + 1;
 //                   sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(firstRow, lastRow, firstCol, lastCol));
 //                   row3 = sheet.CreateRow(1);
 //                   // row3.Height = 10;
 //                   row3.HeightInPoints = 18;
 //                   cell3 = row3.CreateCell(0);
 //                   cell3.CellStyle = mergedCellStyle;
 //                   CouAdd++;
 //                   //  InsertPictureC.ApplyStyleToColumn(sheet,j,i,i, mergedCellStyle);
 //               }

 //           }
 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(5, 5, 0, 1));
 //           row3 = sheet.CreateRow(1);
 //           row3.HeightInPoints = 18;
 //           cell3 = row3.CreateCell(0);
 //           cell3.CellStyle = mergedCellStyle;
 //           // InsertPictureC.ApplyStyleToColumn(sheet, 0, 5, 5, mergedCellStyle);

 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(5, 5, 2, 7));
 //           row3 = sheet.CreateRow(1);
 //           row3.HeightInPoints = 18;
 //           cell3 = row3.CreateCell(0);
 //           cell3.CellStyle = mergedCellStyle;
 //           //   InsertPictureC.ApplyStyleToColumn(sheet, 7, 5, 5, mergedCellStyle);

 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(6, 6, 0, 7));
 //           row3 = sheet.CreateRow(1);
 //           row3.HeightInPoints = 18;
 //           cell3 = row3.CreateCell(0);
 //           cell3.CellStyle = mergedCellStyle;
 //           //  InsertPictureC.ApplyStyleToColumn(sheet, 7, 6, 6, mergedCellStyle);


 //           for (int i = 7; i < 21; i++)
 //           {
 //               sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i, i, 0, 1));
 //               row3 = sheet.CreateRow(i);
 //               row3.HeightInPoints = 18;
 //               cell3 = row3.CreateCell(0);
 //               cell3.CellStyle = mergedCellStyle;


 //               // InsertPictureC.ApplyStyleToColumn(sheet, 0, i, i, mergedCellStyle);
 //           }


 //           firstRow = 0; lastRow = 0; firstCol = 0; lastCol = 0;
 //           CouAdd = 0;

 //           for (int i = 7; i < 21; i++)
 //           {
 //               firstRow = i;
 //               lastRow = i;
 //               CouAdd = 0;
 //               for (int j = 2; j < 4; j++)
 //               {
 //                   firstCol = CouAdd + j;
 //                   lastCol = CouAdd + j + 2;
 //                   sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(firstRow, lastRow, firstCol, lastCol));
 //                   row3 = sheet.CreateRow(i);
 //                   row3.HeightInPoints = 18;
 //                   cell3 = row3.CreateCell(0);
 //                   cell3.CellStyle = mergedCellStyle;
 //                   CouAdd += 2;

 //                   //   InsertPictureC.ApplyStyleToColumn(sheet, j, i, i, mergedCellStyle);
 //               }
 //           }

 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(21, 21, 0, 1));
 //           row3 = sheet.CreateRow(1);
 //           row3.HeightInPoints = 18;
 //           cell3 = row3.CreateCell(0);
 //           cell3.CellStyle = mergedCellStyle;
 //           // InsertPictureC.ApplyStyleToColumn(sheet, 0, 21, 21, mergedCellStyle);

 //           sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(21, 21, 2, 7));
 //           row3 = sheet.CreateRow(1);
 //           row3.HeightInPoints = 18;
 //           cell3 = row3.CreateCell(0);
 //           cell3.CellStyle = mergedCellStyle;
 //           //  InsertPictureC.ApplyStyleToColumn(sheet, 7, 21, 21, mergedCellStyle);

 //           for (int i = 22; i < 25; i++)
 //           {
 //               sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i, i, 1, 7));
 //               row3 = sheet.CreateRow(1);
 //               row3.HeightInPoints = 18;
 //               cell3 = row3.CreateCell(0);
 //               cell3.CellStyle = mergedCellStyle;
 //               // InsertPictureC.ApplyStyleToColumn(sheet, 7, i, i, mergedCellStyle);
 //           }





 //           CouAdd = 0;
 //           for (int j = 0; j < 4; j++)
 //           {

 //               firstCol = CouAdd + j;
 //               lastCol = CouAdd + j + 1;
 //               sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(45, 45, firstCol, lastCol));
 //               row3 = sheet.CreateRow(1);
 //               row3.HeightInPoints = 18;
 //               cell3 = row3.CreateCell(0);
 //               cell3.CellStyle = mergedCellStyle;
 //               CouAdd++;

 //               //  InsertPictureC.ApplyStyleToColumn(sheet, j, 45, 45, mergedCellStyle);
 //           }


 //           for (int i = 46; i < 46 + number + 1; i++)
 //           {
 //               sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i, i, 0, 1));
 //               row3 = sheet.CreateRow(1);
 //               row3.HeightInPoints = 18;
 //               cell3 = row3.CreateCell(0);
 //               cell3.CellStyle = mergedCellStyle;
 //               //  InsertPictureC.ApplyStyleToColumn(sheet, 0, 46, 46, mergedCellStyle);
 //           }



 //           firstRow = 0; lastRow = 0; firstCol = 0; lastCol = 0;
 //           CouAdd = 0;
 //           for (int i = 46; i < 46 + number + 1; i++)
 //           {
 //               firstRow = i;
 //               lastRow = i;
 //               CouAdd = 0;
 //               for (int j = 2; j < 4; j++)
 //               {
 //                   firstCol = CouAdd + j;
 //                   lastCol = CouAdd + j + 2;
 //                   sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(firstRow, lastRow, firstCol, lastCol));
 //                   row3 = sheet.CreateRow(i);
 //                   row3.HeightInPoints = 18;
 //                   cell3 = row3.CreateCell(0);
 //                   cell3.CellStyle = mergedCellStyle;
 //                   CouAdd += 2;

 //                   //    InsertPictureC.ApplyStyleToColumn(sheet, 0, 46, 46, mergedCellStyle);
 //               }
 //           }




 //           for (int i = 1; i < DataStrings.Count; i++)
 //           {

 //               switch (i)
 //               {
 //                   case 22:
 //                       CreateDataRow(sheet, i, DataStrings[i], normalCellStyle, number);
 //                       break;
 //                   case 23:
 //                       CreateDataRow(sheet, i, DataStrings[i], normalCellStyle, number);
 //                       break;
 //                   case 24:
 //                       CreateDataRow(sheet, i, DataStrings[i], normalCellStyle, number);
 //                       break;
 //                   default:
 //                       CreateDataRow(sheet, i, DataStrings[i], mergedCellStyle, number);
 //                       break;

 //               }



 //           }


 //          FixMergedRegionBorders(sheet, workbook, 5, 5, 2, 3, mergedCellStyle);

 //           InsertPicture(workbook, sheet, "1.png", 0, 26, 3, 35);
 //           InsertPicture(workbook, sheet, "1.png", 0, 36, 3, 45);


 //           InsertPicture(workbook, sheet, "1.png", 4, 26, 7, 35);
 //           InsertPicture(workbook, sheet, "1.png", 4, 36, 7, 45);

 //           using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
 //           {
 //               workbook.Write(fs);
 //           }

 //           Console.WriteLine($"Excel 文件已创建: {filePath}");
 //       }

 //       public static ICellStyle CreateCellStyle(IWorkbook workbook, bool isBold, short fontSize,
 //   HorizontalAlignment halign, VerticalAlignment valign,
 //   FillPattern fillPattern, short fillColor)
 //       {
 //           ICellStyle style = workbook.CreateCellStyle();
 //           style.Alignment = halign;
 //           style.VerticalAlignment = valign;
 //           style.FillPattern = fillPattern;
 //           style.FillForegroundColor = fillColor;
 //           style.DataFormat = workbook.CreateDataFormat().GetFormat("0.000");

 //           style.BorderTop = BorderStyle.Thin;
 //           style.BorderBottom = BorderStyle.Thin;
 //           style.BorderLeft = BorderStyle.Thin;
 //           style.BorderRight = BorderStyle.Thin;

 //           style.TopBorderColor = IndexedColors.Black.Index;
 //           style.BottomBorderColor = IndexedColors.Black.Index;
 //           style.LeftBorderColor = IndexedColors.Black.Index;
 //           style.RightBorderColor = IndexedColors.Black.Index;

 //           IFont font = workbook.CreateFont();
 //           font.FontHeightInPoints = fontSize;
 //           font.Boldweight = isBold ? (short)FontBoldWeight.Bold : (short)FontBoldWeight.Normal;
 //           style.SetFont(font);

 //           return style;
 //       }


 //       public static void CreateDataRow(ISheet sheet, int rowIndex, string[] cellValues, ICellStyle style, int number)
 //       {
 //           IRow row = sheet.CreateRow(rowIndex);
 //           for (int i = 0; i < cellValues.Length; i++)
 //           {
 //               ICell cell = row.CreateCell(i);
 //               cell.SetCellValue(cellValues[i]);
 //               cell.CellStyle = style;

 //               switch (rowIndex)
 //               {
 //                   case 11:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "MAX(C48:C" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "MAX(F48:F" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       break;
 //                   case 12:

 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "MIN(C48:C" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "MIN(F48:F" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       break;
 //                   case 13:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "AVERAGE(C48:C" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "AVERAGE(F48:F" + (48 + number - 1).ToString() + ")";
 //                       }

 //                       break;
 //                   case 14:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "STDEV(C48:C" + (48 + number - 1).ToString() + ")";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "STDEV(F48:F" + (48 + number - 1).ToString() + ")";
 //                       }

 //                       break;
 //                   case 15:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "C14+(C15*3)";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "F14+(F15*3)";
 //                       }

 //                       break;
 //                   case 16:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "C14-(C15*3)";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "F14-(F15*3)";
 //                       }

 //                       break;
 //                   case 17:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "((C9+C10)-C14)/(3*C15)";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "((F9+F10)-F14)/(3*F15)";
 //                       }

 //                       break;
 //                   case 18:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "(C14-(C9+C11))/(3*C15)";
 //                       }
 //                       else if (i == 5)
 //                       {
 //                           cell.CellFormula = "(F14-(F9+F11))/(3*F15)";

 //                       }

 //                       break;
 //                   case 19:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "((C9+C10)-(C9+C11))/(6*C15)";
 //                       }
 //                       else if (i == 5)
 //                       {

 //                           cell.CellFormula = "((F9+F10)-(F9+F11))/(6*F15)";
 //                       }

 //                       break;
 //                   case 20:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "MIN(C18:C19)";
 //                       }
 //                       else if (i == 5)
 //                       {
 //                           cell.CellFormula = "MIN(F18:F19)";

 //                       }

 //                       break;
 //                   case 21:
 //                       if (i == 2)
 //                       {
 //                           cell.CellFormula = "IF(OR(C21<G3,F21<G3),\"不合格\",\"合格\")";
 //                       }




 //                       break;

 //               }
 //           }
 //       }



 //       public static void InsertPicture(IWorkbook workbook, ISheet sheet, string imagePath,
 //int col1, int row1, int col2, int row2)
 //       {

 //           byte[] imageData;
 //           using (var fs = new FileStream(imagePath, FileMode.Open))
 //           {
 //               imageData = new byte[fs.Length];
 //               fs.Read(imageData, 0, imageData.Length);
 //           }

 //           int pictureIdx = workbook.AddPicture(imageData, PictureType.JPEG);

 //           IDrawing drawing = sheet.CreateDrawingPatriarch();
 //           IClientAnchor anchor = workbook.GetCreationHelper().CreateClientAnchor();
 //           anchor.Row1 = row1;  
 //           anchor.Col1 = col1;  
 //           anchor.Row2 = row2;  
 //           anchor.Col2 = col2;  

 //           anchor.Dx1 = 50000; 
 //           anchor.Dy1 = 50000; 
 //           IPicture picture = drawing.CreatePicture(anchor, pictureIdx);


 //       }

 //       public static void FixMergedRegionBorders(ISheet sheet, IWorkbook workbook,
 //                                  int firstRow, int lastRow, int firstCol, int lastCol,
 //                                  ICellStyle baseStyle)
 //       {

 //           ICellStyle topBorderStyle = workbook.CreateCellStyle();
 //           topBorderStyle.CloneStyleFrom(baseStyle);
 //           topBorderStyle.BorderTop = BorderStyle.Thin; 

 //           ApplyStyleToRow(sheet, firstRow, firstCol, lastCol, topBorderStyle);

 //           ICellStyle bottomBorderStyle = workbook.CreateCellStyle();
 //           bottomBorderStyle.CloneStyleFrom(baseStyle);
 //           bottomBorderStyle.BorderBottom = BorderStyle.Thin; 

 //           ApplyStyleToRow(sheet, lastRow, firstCol, lastCol, bottomBorderStyle);

 //           ICellStyle leftBorderStyle = workbook.CreateCellStyle();
 //           leftBorderStyle.CloneStyleFrom(baseStyle);
 //           leftBorderStyle.BorderLeft = BorderStyle.Thin; 

 //           ApplyStyleToColumn(sheet, firstCol, firstRow, lastRow, leftBorderStyle);

    
 //           ICellStyle rightBorderStyle = workbook.CreateCellStyle();
 //           rightBorderStyle.CloneStyleFrom(baseStyle);
 //           rightBorderStyle.BorderRight = BorderStyle.Thin; 

 //           ApplyStyleToColumn(sheet, lastCol, firstRow, lastRow, rightBorderStyle);
 //       }

 //       public static void ApplyStyleToRow(ISheet sheet, int rowIndex, int startCol, int endCol, ICellStyle style)
 //       {
 //           IRow row = sheet.GetRow(rowIndex);
 //           for (int c = startCol; c <= endCol; c++)
 //           {
 //               row.GetCell(c).CellStyle = style;
 //           }
 //       }
 //       public static void ApplyStyleToColumn(ISheet sheet, int colIndex, int startRow, int endRow, ICellStyle style)
 //       {
 //           for (int r = startRow; r <= endRow; r++)
 //           {
 //               sheet.GetRow(r).GetCell(colIndex).CellStyle = style;
 //           }
 //       }
    }
}
