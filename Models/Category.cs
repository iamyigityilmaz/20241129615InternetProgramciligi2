namespace DosyaPortali.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<FileItem>? FileItems { get; set; }
    }
}