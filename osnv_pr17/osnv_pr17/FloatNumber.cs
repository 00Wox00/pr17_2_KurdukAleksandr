namespace osnv_pr17
{
    public class FloatNumber
    {
        public double Value { get; set; }
        public int Frequency { get; set; }
        public double NewValue => Value * Frequency;
    }
}