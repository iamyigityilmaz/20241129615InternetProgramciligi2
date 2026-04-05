using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.Models
{
    public class FileItem
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Extension { get; set; }
        public long Size { get; set; }
        public DateTime UploadDate { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}