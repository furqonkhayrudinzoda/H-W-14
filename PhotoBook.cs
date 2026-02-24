namespace HW_14;
public class PhotoBook
{
   private int numPages;
    public PhotoBook()
    {
        numPages = 16;
    }
    public PhotoBook(int numpages)
    {
        numPages = numpages;
    }
    public virtual int GetNumberPages()
    {
        return numPages;
    }
}
