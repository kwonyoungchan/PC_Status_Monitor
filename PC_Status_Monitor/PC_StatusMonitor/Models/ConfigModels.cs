using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace PC_StatusMonitor
{
    [XmlRoot("ProjectConfig")]
    public class ProjectConfig
    {
        [XmlElement("Metadata")]
        public Metadata Metadata { get; set; }

        [XmlArray("Groups")]
        [XmlArrayItem("Group")]
        public List<GroupNode> Groups { get; set; } = new List<GroupNode>();
    }

    public class Metadata
    {
        [XmlElement("ProjectName")]
        public string ProjectName { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Version")]
        public string Version { get; set; }

        [XmlElement("BuildDate")]
        public string BuildDate { get; set; }
    }

    public class GroupNode
    {
        [XmlAttribute("Name")]
        public string Name { get; set; }

        [XmlAttribute("Description")]
        public string Description { get; set; }

        [XmlAttribute("Color")]
        public string Color { get; set; }

        [XmlArray("PcNodes")]
        [XmlArrayItem("PcNode")]
        public List<PcNode> PcNodes { get; set; } = new List<PcNode>();
    }

    public class PcNode
    {
        [XmlAttribute("Name")]
        public string Name { get; set; }

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; }

        [XmlArray("Endpoints")]
        [XmlArrayItem("Endpoint")]
        public List<EndpointNode> Endpoints { get; set; } = new List<EndpointNode>();
    }

    public class EndpointNode
    {
        [XmlAttribute("Name")]
        public string Name { get; set; }

        [XmlAttribute("Direction")]
        public string Direction { get; set; }

        [XmlAttribute("IsLoopback")]
        public bool IsLoopback { get; set; }

        [XmlAttribute("IpAddress")]
        public string IpAddress { get; set; }

        [XmlAttribute("RecvPort")]
        public int RecvPort { get; set; }

        [XmlAttribute("SendPort")]
        public int SendPort { get; set; }
    }
}