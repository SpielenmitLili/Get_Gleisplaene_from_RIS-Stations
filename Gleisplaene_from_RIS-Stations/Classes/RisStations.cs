using System;
using System.Collections.Generic;
using System.Text;

namespace Gleisplaene_from_RIS_Stations.Classes
{
    public class Rootobject
    {
        public RisStations[] Property1 { get; set; }
    }

    public class RisStations
    {
        public string[] administrations { get; set; }
        public Names names { get; set; }
        public Keys keys { get; set; }
        public Location location { get; set; }
        public string postalCode { get; set; }
        public string countryCode { get; set; }
        public string stateCode { get; set; }
        public string municipalityKey { get; set; }
        public string timeZone { get; set; }
        public string validFrom { get; set; }
        public string[] availableTransports { get; set; }
        public string[] availablePhysicalTransports { get; set; }
        public bool isReplacementTransportsAvailable { get; set; }
        public string[] transportAssociations { get; set; }
        public Stopplacegroup[] stopPlaceGroups { get; set; }
        public Stopplaceoperational[] stopPlaceOperationals { get; set; }
        public string createdAt { get; set; }
    }

    public class Names
    {
        public De de { get; set; }
    }

    public class De
    {
        public string nameLong { get; set; }
        public string[] synonyms { get; set; }
        public string nameShort { get; set; }
        public string speechShort { get; set; }
        public string speechLong { get; set; }
        public string metropolis { get; set; }
        public string nameLocal { get; set; }
        public string symbol { get; set; }
    }

    public class Keys
    {
        public string eva { get; set; }
        public string ifopt { get; set; }
        public string ebhf { get; set; }
        public string rl100 { get; set; }
        public string uic { get; set; }
        public string[] alternativeRl100 { get; set; }
        public string epa { get; set; }
        public string ibnr { get; set; }
        public string stada { get; set; }
    }

    public class Location
    {
        public float lat { get; set; }
        public float lon { get; set; }
    }

    public class Stopplacegroup
    {
        public string type { get; set; }
        public string[] members { get; set; }
    }

    public class Stopplaceoperational
    {
        public string rl100 { get; set; }
        public string rl100NameShort { get; set; }
        public string rl100Name { get; set; }
        public string status { get; set; }
        public Owner owner { get; set; }
        public string primaryLocationCode { get; set; }
    }

    public class Owner
    {
        public string name { get; set; }
        public Organisationalunit organisationalUnit { get; set; }
    }

    public class Organisationalunit
    {
        public string name { get; set; }
        public int number { get; set; }
    }

}
