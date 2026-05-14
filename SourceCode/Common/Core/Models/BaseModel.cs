namespace Common.Core.Models
{
    public class BaseModel
    {
        public BaseModel()
        {
            this.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
            this.UpdatedAt = this.CreatedAt;
        }

        public bool Active { get; set; } = true;

        public bool Archive { get; set; } = false;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}