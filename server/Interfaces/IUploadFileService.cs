using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CloudinaryDotNet.Actions;
using server.Models;

namespace Message_app.Interfaces
{
    public interface IUploadFileService
    {
        Task<Attachment> UploadFileAsync(Stream fileStream, string fileType);
    }
}