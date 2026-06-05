namespace AmirsShop.Models;

public class Comment
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Author { get; set; }

    public string Content { get; set; }
}
//Контент никак не фильтруется.Это база для XSS.

