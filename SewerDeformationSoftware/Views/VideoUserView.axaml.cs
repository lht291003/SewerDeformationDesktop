namespace SewerDeformationSoftware.Views;

public partial class VideoUserView : UserControl
{
    public VideoUserView()
    {
        InitializeComponent();

        ((Video)DataContext!).BitmapUpdated += PropertyName =>
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                switch (PropertyName)
                {
                    case nameof(Video.NPltImage):

                        ImgTL.InvalidateVisual();

                        ImgBL.InvalidateVisual();

                        break;

                    case nameof(Video.MaskImage):

                        ImgTR.InvalidateVisual();

                        break;

                    case nameof(Video.PPltImage):

                        ImgBR.InvalidateVisual();

                        break;
                }
            }, DispatcherPriority.Render);
        };
    }
}