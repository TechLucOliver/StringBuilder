using MeuPrograma.Entities;
using System.Globalization;

class Programa
{
    static void Main(String[] args)
    {
        DateTime moment = DateTime.Parse("21/06/2018 13:05:44");
        string title = "Traveling to New Zealand";
        string content = "I'm going to visit this wonderful country!";
        int likes = 12;

        Post firstPost = new Post(moment, title, content, likes);

        Comment c1 = new Comment("Have a nice trip");
        Comment c2 = new Comment("Wow that's awesome!");
        firstPost.AddComment(c1);
        firstPost.AddComment(c2);

        moment = DateTime.Parse("28/07/2018 23:14:19");
        title = "Good night guys";
        content = "See you tomorrow";
        likes = 5;

        Post secondPost = new Post(moment, title, content, likes);

        Comment c3 = new Comment("Good night");
        Comment c4 = new Comment("May the Force be with you");
        secondPost.AddComment(c3);
        secondPost.AddComment(c4);

        Console.WriteLine(firstPost);
        Console.WriteLine();
        Console.WriteLine(secondPost);
    }


}


