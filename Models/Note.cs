public class Note
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? content { get; set; }
    public DateTime Created { get; set; } = DateTime.Now;

    public Note(int id, string title, string content, DateTime created)
    {
        this.Id = id; 
        this.Title = title; 
        this.content = content; 
        this.Created = created; 
    }

}