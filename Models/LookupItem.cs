namespace CallCenterATS.Models
{
    public class LookupItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public override string ToString() => Name;
    }
}
