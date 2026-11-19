using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InterviewDetail Data Structure.
    /// </summary>
    [Serializable]
    public class InterviewDetail : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("competency_details")]
        [XmlArrayItem("competency_details")]
        public List<CompetencyDetails> CompetencyDetails { get; set; }

        /// <summary>
        /// 综合评估
        /// </summary>
        [XmlElement("comprehensive_evaluation")]
        public ComprehensiveEvaluation ComprehensiveEvaluation { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("detection_detail")]
        [XmlArrayItem("detection_detail")]
        public List<DetectionDetail> DetectionDetail { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("question_details")]
        [XmlArrayItem("question_details")]
        public List<QuestionDetails> QuestionDetails { get; set; }
    }
}
