using Microsoft.AspNetCore.Http;

namespace Application.Dtos
{
    public class AttachmentDto
    {
        public IFormFile File { get; set; } = null!;
        public int TaskItemId { get; set; }
    }
}
