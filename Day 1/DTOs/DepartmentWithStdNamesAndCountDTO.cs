    namespace Day_1.DTOs
    {
        public class DepartmentWithStdNamesAndCountDTO
        {
            public string Name { get; set; }
            public string Location { get; set; }
            public string PhoneNumber { get; set; }
            public string Manger { get; set; }

            public List<StudentDTO> Students { get; set; }
            public int StudentCount { get; set; }
            public string Message { get; set; }
    }
    }
