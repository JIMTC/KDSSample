namespace KDSSample.Application.Ports
{
    public interface IMenuTextLocalizer
    {
        string LocalizeProductName(string sourceText);

        string LocalizeModifier(string sourceText);

        string LocalizeUi(string key);
    }
}
