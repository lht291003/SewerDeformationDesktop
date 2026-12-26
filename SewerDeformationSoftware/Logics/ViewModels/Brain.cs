namespace SewerDeformationSoftware.Logics.ViewModels;

public class Brain : Basis
{
    public ICommand ControlDisplayCommand { get; set; }

    public Brain()
    {
        ControlDisplayCommand = new ARelayCommand<List<Object>>(Object => Object != null, Package => ShowWorkForm(Package));
    }

    Task ShowView(Panel Screen, Type ViewType, Func<UserControl> UV)
    {
        Screen.Children.ToList().ForEach(UC => UC.IsVisible = false);

        UserControl? Existing = Screen.Children.OfType<UserControl>().FirstOrDefault(Panel => Panel.GetType() == ViewType);

        if (Existing != null)
        {
            Existing.IsVisible = true;
        }
        else
        {
            Screen.Children.Add(UV());
        }

        return Task.CompletedTask;
    }

    Task ShowWorkForm(List<Object> Package)
    {
        Panel Displays = Package.OfType<Panel>().FirstOrDefault()!;

        ListBox Menu = Package.OfType<ListBox>().FirstOrDefault()!;

        String GetName = (Menu.SelectedItem as ListBoxItem)?.Name!;

        switch (GetName)
        {
            case "BuildView":

                ShowView(Displays, typeof(BuildUserView), () => new BuildUserView());

                break;

            case "PhotoView":

                ShowView(Displays, typeof(PhotoUserView), () => new PhotoUserView());

                break;

            case "VideoView":

                ShowView(Displays, typeof(VideoUserView), () => new VideoUserView());

                break;
        }

        return Task.CompletedTask;
    }
}