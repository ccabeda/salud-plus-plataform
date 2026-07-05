

namespace Domain.Entities
{
    public class AttachedFile
    {
        public Guid Id { get; set; } 
        public byte[] Bytes { get; set; } = Array.Empty<byte>();
        public string ContentType { get; set; } = string.Empty;


        public Guid SessionId { get; set; }
        public virtual Session Session { get; set; } = null!;
    }
}
