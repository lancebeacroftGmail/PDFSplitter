// See https://aka.ms/new-console-template for more information




//2016.0 XF (X260)

string filename = args[0];
System.IO.FileInfo fi = new FileInfo(filename);
PdfPageReader ppr = new PdfPageReader(filename);
PdfPageCopier pdc = new PdfPageCopier();    

int TotalPages = ppr.GetPageCount(filename);
int subDocumentId = 0;
string subDocumentName = ($"{fi.DirectoryName}\\{fi.Name.Replace(".pdf", "")}_{subDocumentId.ToString()}.pdf");
string subDocumentNameText = ($"{fi.DirectoryName}\\{fi.Name.Replace(".pdf", "")}_{subDocumentId.ToString()}.txt");
for (int pageCount = 1; pageCount <= TotalPages; pageCount++)
{ 
    try
    {
        string pageText = "";
        pageText = ppr.ReadPage(filename, pageCount);
        if (pageText.IndexOf("2016.0 XF (X260)") > 0|| pageText.IndexOf("PUBLISHED:") > 0)
        {
            subDocumentId += 1;
            subDocumentName= ($"{fi.DirectoryName}\\{fi.Name.Replace(".pdf", "")}_{subDocumentId.ToString()}.pdf");
            subDocumentNameText = ($"{fi.DirectoryName}\\{fi.Name.Replace(".pdf", "")}_{subDocumentId.ToString()}.txt");
           
        }
        Console.WriteLine($"{pageCount} => {subDocumentName}");
        pdc.CopyPage(filename, pageCount, subDocumentName, true);
        File.AppendAllText(subDocumentNameText, pageText);
    }
    catch (Exception)
    {
        throw;
    }
}

