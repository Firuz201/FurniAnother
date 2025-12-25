namespace Furni.Models
{
    public class Blog
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        public int employeId { get; set; }//---

        public Employee? Employee { get; set; }//---

        public DateTime postedDate { get; set; }//----

        public string imageName { get; set; }

        public string imageUrl { get; set; }
    }


}
