namespace DocShare.Options
{
    public class DocumentOptions
    {
        public string DocumentRoot { get; set; } = string.Empty;
        public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    }
}
