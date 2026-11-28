using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using TechnoCurveCore.Services;
using Microsoft.AspNetCore.Hosting;

namespace TechnoCurveInfrastructure.Repositories.Services {
    public class ImageManagementService : IImageManagementService {
        private readonly string _imagesRoot;
        private readonly HashSet<string> _allowedExtensions = new(StringComparer.OrdinalIgnoreCase){
                ".jpg", ".jpeg", ".png"
        };
        
        private const long _maxFileSizeBytes = 3 * 1024 * 1024; // 3 MB to each image

        public ImageManagementService(IWebHostEnvironment environment){
            var webRoot = environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRoot)){
                webRoot = Path.Combine(environment.ContentRootPath,"wwwroot");
            }
            this._imagesRoot = Path.Combine(webRoot,"Images");
            Directory.CreateDirectory(this._imagesRoot);
        }

        async Task<List<string>> IImageManagementService.AddImageAsync(IFormFileCollection files, string src){

            if (files == null || files.Count == 0){
                throw new ArgumentException($"there are no received files!");
            }

            if (string.IsNullOrWhiteSpace(src)){
                throw new ArgumentException($"Oops, your {src} is empty!");
            }

            //avoid hacking by do path traversal
            if (src.Contains(".."))
                throw new InvalidOperationException("Invalid image path.");

            var folderName = Path.GetFileName(src.Trim());//Get-Folder-Name without any extra spaces
            
            if (string.IsNullOrWhiteSpace(folderName)){
                throw new ArgumentException("Invalid folder name.", nameof(src));
            }

            var targetDirectory = Path.Combine(_imagesRoot, folderName);

            if (!Directory.Exists(targetDirectory)) {
                Directory.CreateDirectory(targetDirectory);
            }

            var savedPaths = new List<string>();


            foreach (var item in files){
                if (item.Length > 0 && item != null){
                    if (item.Length > _maxFileSizeBytes){
                        throw new InvalidOperationException($"File '{item.FileName}' exceeds the maximum allowed size.");
                    }

                    var extension = Path.GetExtension(item.FileName);
                    
                    if (string.IsNullOrWhiteSpace(extension) || !_allowedExtensions.Contains(extension))
                        throw new InvalidOperationException($"File extension '{extension}' is not allowed.");

                    
                    var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";

                    //targetDirectory: C:\App\wwwroot\images
                    //fileName: 12345.jpg
                    //physicalPath:C:\App\wwwroot\images\12345.jpg [ on the server ]
                    var physicalPath = Path.Combine(targetDirectory, fileName);

                    //[imageSource]: It is the relative URL path that we store in the database and display the image in the browser
                    var imageSource = $"/Images/{folderName}/{fileName}";                   

                    try {
                        using (FileStream streaming = new FileStream(physicalPath, FileMode.Create)){
                            await item.CopyToAsync(streaming); // that enable file data to be created into our server
                        }
                        savedPaths.Add(imageSource);
                    }
                    catch (Exception ex) {
                        throw new Exception($"something went wrong about creating image: {ex.Message}");
                    } 
                }
            }
            return savedPaths;
        }

        void IImageManagementService.DeleteImage(string src){
            if (string.IsNullOrWhiteSpace(src)) {
                throw new ArgumentException($"Oops, your {nameof(src)} is empty or have something wrong!");
            }

            //DeCoding URL Path : to avoid any mistakes about sending images into our server also to be fitness to OS
            string decodedPath = Uri.UnescapeDataString(src).Trim();

            //avoid hacking by do path traversal
            if (decodedPath.Contains(".."))
                throw new InvalidOperationException("Invalid image path.");

            //[ Path.DirectorySeparatorChar ]: "Smart translator" automatically selects the appropriate slash shape according to the type of server or device, without you having to type it by hand.

            //shortly, it will handle path to be matched with current storage location either on the server or on the cloud or another...

            // [ the main idea of this process ] Because it is responsible for ensuring that the path to the image we are trying to delete actually lies within the allowed images folder, and not somewhere else on the server.

            //after we remove slash [ / or \\ ] from start of path, we will do replace another slash to be enable get corrected path that exist in our server / storage location

            var normalizedRelative = decodedPath.TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);
            
            var imagesPrefix = "Images" + Path.DirectorySeparatorChar;
            //Path.DirectorySeparatorChar [ it will handle slash don't worry about Images/ or Images\ ]

            if (normalizedRelative.StartsWith(imagesPrefix, StringComparison.OrdinalIgnoreCase)){
                //[imagesPrefix.Length..]
                //it will remove [ Images ] after we ensure that be exist to avoid duplicate this folder [ Images ] it from our server or storage location when we want to merge it with _imageRoot
                
                //[ Example about expected result after normalizedRelative on windows ] Images\products\phone.png
                //Then we will be as [ products\phone.png ]
                normalizedRelative = normalizedRelative[imagesPrefix.Length..];
            }

            //[ GetFullPath - it will return main | absolute path not relative / shorted ] like:
            //: C:\Project\wwwroot\Images\Categories\image.jpg

            var allowedRoot = Path.GetFullPath(_imagesRoot) + Path.DirectorySeparatorChar;
            var fullFilePath = Path.GetFullPath(Path.Combine(_imagesRoot, normalizedRelative));

            if (!fullFilePath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Invalid file path.");

            if (File.Exists(fullFilePath)) {
                File.Delete(fullFilePath);
            }
        }
    }
}
