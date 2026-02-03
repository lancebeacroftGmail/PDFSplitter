using UglyToad.PdfPig;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

public  class PdfPageCopier
{
    /// <summary>
    /// Copies a page from a source PDF into a target PDF.
    /// If append = true, the target PDF is opened and the page is added.
    /// If append = false, a new target PDF is created.
    /// </summary>
    /// 

    UglyToad.PdfPig.PdfDocument SourceFile;
    PdfSharp.Pdf.PdfDocument source;

    public  void CopyPage(
        string sourcePath,
        int pageNumber,
        string targetPath,
        bool append = true)
    {
        // Validate page number using PdfPig


        if (SourceFile==null)
        {
            SourceFile = UglyToad.PdfPig.PdfDocument.Open(sourcePath);
        }

        using (SourceFile)
        {
            if (pageNumber < 1 || pageNumber > SourceFile.NumberOfPages)
                throw new System.ArgumentOutOfRangeException(nameof(pageNumber));
        }

        // Open source with PdfSharp (for page copying)

        if (source==null)
        {
            source = PdfReader.Open(sourcePath, PdfDocumentOpenMode.Import);
        }

       
            PdfSharp.Pdf.PdfDocument target;

            if (append && File.Exists(targetPath))
            {
                // Append to existing file
                target = PdfReader.Open(targetPath, PdfDocumentOpenMode.Modify);
            }
            else
            {
                // Create new file
                target = new PdfSharp.Pdf.PdfDocument();
            }

            // PdfSharp pages are 0-indexed
            var page = source.Pages[pageNumber - 1];
            target.AddPage(page);

            target.Save(targetPath);
            target.Close();
        
    }
}