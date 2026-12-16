using System;

namespace TechnoCurveCore.DTOs {
    public class EmailDTO {
        public string From { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }

        public EmailDTO(string from, string to, string subject, string content){
            From = from;
            To = to;
            Subject = subject;
            Content = content;
        }
    }
}
