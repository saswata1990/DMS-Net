namespace DMS.WebApp.Services
{
    public interface IPdfRenderService
    {
        Task<byte[]> RenderPageAsync(
            string pdfPath,
            int pageNumber,
            string userName);
    }
}
