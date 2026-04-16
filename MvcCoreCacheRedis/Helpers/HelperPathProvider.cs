namespace MvcCoreCacheRedis.Helpers
{
    public enum Folders { Images = 0, Documents = 1 }
    public class HelperPathProvider
    {
        private IWebHostEnvironment hostEnvironment;
        public HelperPathProvider(IWebHostEnvironment hostEnvironment)
        {
            this.hostEnvironment = hostEnvironment;
        }

        public string MapPath(Folders folder, string fileName)
        {
            string carpeta = "";
            if (folder == Folders.Images)
            {
                carpeta = "images";
            }
            else
            {
                carpeta = "documents";
            }
            string path = Path.Combine(this.hostEnvironment.WebRootPath, carpeta, fileName);
            return path;
        }

    }
}
