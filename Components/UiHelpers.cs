using MudBlazor;

namespace AutoLog.Components;

public static class UiHelpers
{
    public static Color StatusColor(string status) => status switch
    {
        "OK" => Color.Success,
        "Uskoro servis" => Color.Warning,
        _ => Color.Error
    };

    public static Color RegistrationColor(int daysLeft) =>
        daysLeft < 0 ? Color.Error : daysLeft <= 30 ? Color.Warning : Color.Success;
}
