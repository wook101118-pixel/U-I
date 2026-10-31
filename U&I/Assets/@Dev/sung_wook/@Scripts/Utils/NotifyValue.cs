namespace sung_wook.Utils
{
    public class NotifyValue<T>
    {
        public delegate void ValueChangedHandler(T before, T after);
        public event ValueChangedHandler OnValueChanged;

        private T _value;
        
        public T Value
        {
            get => _value;

            set
            {
                T before  = _value;
                _value = value;
                if (!before.Equals(_value))
                {
                    OnValueChanged?.Invoke(before, _value);
                }
            }
        }

        public NotifyValue()
        {
            _value = default(T);
        }
        
        public NotifyValue(T value)
        {
            _value = value; 
        }
    }
}