namespace SewerDeformationSoftware.Logics.ViewModels;

public class Video : Basis
{
    public String VideoName { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String VideoPath { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public Boolean IsCompleted { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = false;

    public Boolean IsCommenced { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = false;

    public String Shape { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String State { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Phase { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Delta { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String AspectRatio { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Orientation { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Deformation { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Resemblance { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String Distinction { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String VReportPath { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public String EReportPath { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = String.Empty;

    public WriteableBitmap? NPltImage { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = null;

    public WriteableBitmap? PPltImage { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = null;

    public WriteableBitmap? MaskImage { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = null;

    public Int32 Distance { get; set => NotifyToUIAndSetIfChanged(value, ref field); } = 0;

    List<ValueTuple<Mat, Mat, Mat, Dictionary<String, Object>?>> SegmentLogs { get; } = [];

    public static AvaPlot DePlotChart { get; } = new();

    public static AvaPlot SpPlotChart { get; } = new();

    public event Action<String>? BitmapUpdated;

    public ICommand OpenVideoFile { get; set; } = null!;

    public ICommand OpenExcelFile { get; set; } = null!;

    public ICommand DownloadFiles { get; set; } = null!;

    public ICommand Browse { get; set; } = null!;

    public ICommand Remove { get; set; } = null!;

    public ICommand Accept { get; set; } = null!;

    public ICommand CutOff { get; set; } = null!;

    public ICommand Dragop { get; set; } = null!;

    public Video()
    {
        Browse = new FRelayCommand<Object>(Obj => Obj == null, async Obj => await BrowseVideo());

        Remove = new FRelayCommand<Object>(Obj => Obj == null, async Obj => await RemoveVideo());

        CutOff = new FRelayCommand<Object>(Obj => Obj == null, async Obj => await CutOffVideo());

        Accept = new FRelayCommand<Object>(Obj => Obj == null, async Obj => await AnalyzeVideo());

        OpenVideoFile = new ARelayCommand<Object>(Obj => FinishedVideo(), File => DisplayVideo());

        OpenExcelFile = new ARelayCommand<Object>(Obj => FinishedExcel(), File => DisplayExcel());

        Dragop = new FRelayCommand<Object>(Obj => Obj != null, async Obj => await DropVideo(Obj));

        DownloadFiles = new FRelayCommand<Object>(Obj => FinishedFiles(), async File => await DownloadData());
    }

    async Task DownloadData()
    {
        IStorageProvider SP = Miscell.TopmostWindow()!.StorageProvider;

        IStorageFile? ZipFilePicked = await SP.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Lưu nhật ký phân đoạn",

            SuggestedFileName = "ResultLog",

            DefaultExtension = "Zip",

            FileTypeChoices = [new FilePickerFileType("Zip File") { Patterns = ["*.Zip"] }],
        });

        if (ZipFilePicked != null)
        {
            if (Miscell.IsFileLocked(VReportPath))
            {
                await Message.ShowErrors($"Tệp Video đang được chạy bởi các tiến trình khác");

                return;
            }

            if (Miscell.IsFileLocked(EReportPath))
            {
                await Message.ShowErrors($"Tệp Excel đang được chạy bởi các tiến trình khác");

                return;
            }

            String GetPath = ZipFilePicked.Path.LocalPath;

            await Task.Run(() =>
            {
                using ZipArchive Zip = ZipFile.Open(GetPath, ZipArchiveMode.Update);

                Zip.CreateEntryFromFile(VReportPath, Path.GetFileName(VReportPath));

                Zip.CreateEntryFromFile(EReportPath, Path.GetFileName(EReportPath));
            });

            await Message.ShowSuccess($"Tệp Video và Excel đã được nén và lưu lại");
        }
    }

    Task DisplayVideo()
    {
        Process.Start(new ProcessStartInfo(VReportPath) { UseShellExecute = true });

        return Task.CompletedTask;
    }

    Task DisplayExcel()
    {
        Process.Start(new ProcessStartInfo(EReportPath) { UseShellExecute = true });

        return Task.CompletedTask;
    }

    Boolean FinishedVideo() => !String.IsNullOrEmpty(VReportPath);

    Boolean FinishedExcel() => !String.IsNullOrEmpty(EReportPath);

    Boolean FinishedFiles() => FinishedVideo() && FinishedExcel();

    Task ReleaseBitmap(WriteableBitmap? Now, Action<WriteableBitmap?> SetNull)
    {
        if (Now != null)
        {
            SetNull(null);

            Now.Dispose();
        }

        return Task.CompletedTask;
    }

    async Task RemoveVideo()
    {
        if (await Message.ShowConfirm("Bạn có chắc chắn muốn xóa video này?"))
        {
            if (YOLOSeg.Models.IsRunning)
            {
                await Message.ShowErrors("Không thể xóa, vui lòng chờ video suy luận hoàn tất!");
            }
            else
            {
                VideoPath = String.Empty;

                VideoName = String.Empty;

                await RefeshData();
            }
        }
    }

    Task UpdateBitmap(Mat New, WriteableBitmap? Now, Action<WriteableBitmap?> Set, String PptName)
    {
        if (Now != null)
        {
            WriteableBitmapConverter.ToWriteableBitmap(New, Now);

            BitmapUpdated?.Invoke(PptName);
        }
        else
        {
            WriteableBitmap NewBitmap = New.ToWriteableBitmap();

            Set(NewBitmap);
        }

        return Task.CompletedTask;
    }

    Task RefeshData()
    {
        Shape = String.Empty;

        State = String.Empty;

        Phase = String.Empty;

        Delta = String.Empty;

        ReleaseBitmap(NPltImage, NewValue => NPltImage = NewValue);

        ReleaseBitmap(PPltImage, NewValue => PPltImage = NewValue);

        ReleaseBitmap(MaskImage, NewValue => MaskImage = NewValue);

        AspectRatio = String.Empty;

        Orientation = String.Empty;

        Deformation = String.Empty;

        Distinction = String.Empty;

        Resemblance = String.Empty;

        VReportPath = String.Empty;

        EReportPath = String.Empty;

        IsCompleted = false;

        IsCommenced = false;

        return Task.CompletedTask;
    }

    Task CutOffVideo()
    {
        if (IsCommenced)
        {
            IsCommenced = default;
        }

        return Task.CompletedTask;
    }

    async Task DropVideo(Object ObjVideo)
    {
        if (ObjVideo is DragEventArgs Event && Event.DataTransfer.TryGetFiles() is { } DroppedFiles)
        {
            if (DroppedFiles.Length == 1)
            {
                StringComparison Case = StringComparison.OrdinalIgnoreCase;

                String[] Extensions = [".MP4", ".MOV", ".WEBM"];

                String GetPath = DroppedFiles[0].Path.LocalPath;

                if (Extensions.Any(Extension => Extension.Equals(Path.GetExtension(GetPath), Case)))
                {
                    VideoName = DroppedFiles[0].Name;

                    VideoPath = DroppedFiles[0].Path.LocalPath;
                }
                else
                {
                    await Message.ShowErrors("Tệp tin không hợp lệ hoặc không đúng định dạng video");
                }
            }
            else
            {
                await Message.ShowErrors("Chức năng này chỉ cho phép chấp nhận một video duy nhất");
            }
        }
    }

    async Task BrowseVideo()
    {
        IStorageProvider GetStorageProvider = Miscell.TopmostWindow()!.StorageProvider;

        IReadOnlyList<IStorageFile> Files = await GetStorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            FileTypeFilter = [new FilePickerFileType("Video / Clip") { Patterns = ["*.MP4", "*.MOV", "*.WEBM"] }],

            Title = "Tải dữ liệu",

            AllowMultiple = false,
        });

        if (Files.Count >= 1)
        {
            VideoName = Files[0].Name;

            VideoPath = Files[0].Path.LocalPath;
        }
    }

    async Task AnalyzeVideo()
    {
        if (YOLOSeg.Models.KeyYSModel != null)
        {
            using FileStream Video = new(VideoPath, new FileStreamOptions() { });

            using VideoCapture Capture = new(Video, VideoCaptureAPIs.FFMPEG, []);

            using Mat Frame = new();

            if (Capture.IsOpened())
            {
                await RefeshData();

                YOLOSeg.Models.IsRunning = !IsCompleted;

                IsCommenced = true;

                Int32 FrmCount = 0;

                while (IsCommenced)
                {
                    if (Capture.Read(Frame))
                    {
                        FrmCount++;

                        (Mat, Mat, RotatedRect?, Dictionary<String, Object>?) Result = await Compute.Quantifies(YOLOSeg.Models.KeyYSModel, Frame);

                        Mat PlottedImage = Result.Item1;

                        Mat PlottedBMask = Result.Item2;

                        Mat PreShapedBinaryMask = Result.Item2;

                        RotatedRect? ShapeSpecs = Result.Item3;

                        PlottedBMask = Compute.GetDrawnMask(PreShapedBinaryMask, ShapeSpecs, Shape);

                        await UpdateBitmap(PlottedBMask, MaskImage, NewValue => MaskImage = NewValue, nameof(MaskImage));

                        await UpdateBitmap(PlottedImage, NPltImage, NewValue => NPltImage = NewValue, nameof(NPltImage));

                        Dictionary<String, Object>? Specifications = Result.Item4;

                        Shape = Specifications?["Shape"].ToString()!;

                        State = Specifications?["State"].ToString()!;

                        Orientation = Specifications?["Orientation"].ToString()!;

                        Double GetAspectRatioValue = Convert.ToDouble(Specifications?["AspectRatio"]);

                        Double GetDeformationValue = Convert.ToDouble(Specifications?["Deformation"]);

                        AspectRatio = (GetAspectRatioValue == -1) ? String.Empty : $"{(GetAspectRatioValue * 100):F9}%";

                        Deformation = (GetDeformationValue == -1) ? String.Empty : $"{(GetDeformationValue * 100):F9}%";

                        (Mat, Mat, Mat, Dictionary<String, Object>?) Record = (PlottedImage, PlottedBMask, PreShapedBinaryMask, Specifications);

                        SegmentLogs.Add(Record);

                        if (FrmCount > Distance)
                        {
                            (Mat Display, Mat, Mat, Dictionary<String, Object>?) PreLog = SegmentLogs.ElementAtOrDefault(FrmCount - Distance - 1);

                            await UpdateBitmap(PreLog.Display, PPltImage, Value => PPltImage = Value, nameof(PPltImage));

                            (String, String, String, String) Pp = Compute.Quantifies((Result.Item2, Result.Item4), (PreLog.Item3, PreLog.Item4));

                            Resemblance = Pp.Item1;

                            Distinction = Pp.Item2;

                            Delta = Pp.Item3;

                            Phase = Pp.Item4;
                        }
                    }
                    else
                    {
                        IsCommenced = false;
                    }
                }

                IsCompleted = true;

                Dictionary<String, Object>?[] SpecificationList = [.. SegmentLogs.Select(X => X.Item4)];

                Visualization.ShowSpChart(SpPlotChart, SpecificationList);

                Visualization.ShowDeChart(DePlotChart, SpecificationList);

                Waiting.ShowProgressRing();

                (String VideoReportPath, String ExcelReportPath) = await Storage.GetReport(SegmentLogs);

                Waiting.HideProgressRing();

                VReportPath = VideoReportPath;

                EReportPath = ExcelReportPath;
            }

            SegmentLogs.ForEach(PerSegment =>
            {
                PerSegment.Item1?.Dispose();

                PerSegment.Item2?.Dispose();

                PerSegment.Item3?.Dispose();
            });

            SegmentLogs.Clear();

            YOLOSeg.Models.IsRunning = false;
        }
        else
        {
            await Message.ShowErrors("Không thể thực hiện suy luận do mô hình hiện chưa được tải lên");
        }
    }
}