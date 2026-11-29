namespace SewerDeformationSoftware.Logics.Converters;

public class Bool2Vision : IValueConverter
{
    public Object? Convert(Object? Value, Type TargetType, Object? Parameter, CultureInfo Culture)
    {
        String Mode = Parameter!.ToString()!;

        if (Mode.Equals("Began"))
        {
            return Value is false;
        }

        if (Mode.Equals("Break"))
        {
            return Value is true;
        }

        if (Mode.Equals("Final"))
        {
            return Value is true;
        }

        return BindingOperations.DoNothing;
    }

    public Object? ConvertBack(Object? Value, Type TargetType, Object? Parameter, CultureInfo Culture)

                                                                       => BindingOperations.DoNothing;
}