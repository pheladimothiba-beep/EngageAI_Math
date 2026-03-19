using System;
using System.Collections.Generic;
using System.Text;

namespace EngageAI_Math.Models
{
    public class LearnerConcept
    {
        public int ConceptId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
