using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        List<Video> _videos = new List<Video>();

        Video video1 = new Video("Kittens!", "CrazyCatLady111", 540);
        _videos.Add(video1);
        Comment comment11 = new Comment("paper clip", "I love kittens!");
        video1.AddComment(comment11);
        Comment comment12 = new Comment("cady", "Soo cute!");
        video1.AddComment(comment12);
        Comment comment13 = new Comment("kitten lover", "I have ten kittens.");
        video1.AddComment(comment13);
        Comment comment14 = new Comment("someguy", "Can I have one?");
        video1.AddComment(comment14);
        
        Video video2 = new Video("How to Bake a Pie", "John Brown", 180);
        _videos.Add(video2);
        Comment comment21 = new Comment("chip clip", "Super Yummy");
        video2.AddComment(comment21);
        Comment comment22 = new Comment("someguy", "Can I have one?");
        video2.AddComment(comment22);
        Comment comment23 = new Comment("susan", "Pumkin pie is the best!");
        video2.AddComment(comment23);

        Video video3 = new Video("Robot Dance", "SciGuy", 320);
        _videos.Add(video3);
        Comment comment31 = new Comment("snipper clip", "Dance Robot!");
        video3.AddComment(comment31);
        Comment comment32 = new Comment("chibi robo", "xaisn qient toot.");
        video3.AddComment(comment32);
        Comment comment33 = new Comment("someguy", "Can I have one?");
        video3.AddComment(comment33);
        Comment comment34 = new Comment("george", "Little robot has got some moves!");
        video3.AddComment(comment34);
        

        foreach (Video video in _videos)
        {
            video.DisplayVideoInfo();
            Console.WriteLine();
        }
    }
}