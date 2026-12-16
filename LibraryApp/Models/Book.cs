using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublishYear { get; set; }
    public int Pages { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    public int AuthorId { get; set; }
    public int GenreId { get; set; }

    public virtual Author? Author { get; set; }
    public virtual Genre? Genre { get; set; }

    public override string ToString()
    {
        var availability = IsAvailable ? "Available" : "Not Available";
        return $"{Title} ({PublishYear}, {Pages} стор., ISBN: {ISBN}) — {availability}";
    }
}