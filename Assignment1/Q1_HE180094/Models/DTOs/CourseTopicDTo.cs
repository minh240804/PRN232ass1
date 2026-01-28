namespace Q1_HE180094.Models.DTOs
{
    public class CourseTopicDTo
    {
        public int CourseId { get; set; }
        public string? Title { get; set; }

        public List<TopicDTO> Topics { get; set; } = new List<TopicDTO>();
    }


    public class TopicDTO
    {
        public int TopicId { get; set; }
        public string? Name { get; set; }
    }


    public class CoursePutDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? InstructorId { get; set; }
    }
}
