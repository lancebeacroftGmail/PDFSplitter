
using System.IO;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

public class PdfPageReader
{
    PdfDocument pdfDocument;

    public PdfPageReader(string FileName)
    {
         pdfDocument = PdfDocument.Open(FileName);
    }

    public string ReadPage(string filePath, int pagenumber)
    {
            Page page = pdfDocument.GetPage(pagenumber);   // PdfPig pages are 1‑indexed
            return page.Text;
    }

    public int GetPageCount(string path)
    {
            return pdfDocument.NumberOfPages;
    }
}