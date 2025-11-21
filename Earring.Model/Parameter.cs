namespace Earring.Model
{
    public class Parameter<T>
    {
        public Parameter(T Min, T value, T Max)
        {
            MaxValue = Max;
            MinValue = Min;
            Value = value;
        }
        public T MaxValue { get; set; }
        public T MinValue { get; set; }
        public T Value { get; set; }
    }
}