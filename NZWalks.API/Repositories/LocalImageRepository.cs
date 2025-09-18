using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment, 
            IHttpContextAccessor httpContextAccessor,
            NZWalksDbContext dbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
        }
        public async Task<Image> Upload(Image image)
        {
            var localFilePath = Path.Combine(webHostEnvironment
                                    .ContentRootPath, "Images",
                                    $"{image.FileName}{image.FileExtension}");

            // Checks the Folder
            //var imagesFolder = Path.Combine(webHostEnvironment.ContentRootPath, "Images");
            //if (!Directory.Exists(imagesFolder))
            //{
            //    Directory.CreateDirectory(imagesFolder);
            //}
            //var localFilePath = Path.Combine(imagesFolder, $"{image.FileName}{image.FileExtension}");


            // Upload Image to local Path
            using var stream = new FileStream(localFilePath, FileMode.Create);  // FileMode -> Specifies how the OS should open the file | creates a new file.
            await image.File.CopyToAsync(stream);

            // https://localhost:portNumber/images/image.png
            var urlFilePath = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}{httpContextAccessor.HttpContext.Request.PathBase}/Images/{image.FileName}{image.FileExtension}";

            image.FilePath = urlFilePath;

            // Add Images to the Image Table
            await dbContext.Images.AddAsync(image);
            await dbContext.SaveChangesAsync();

            return image;
        }
    }
}
